using Npgsql;

namespace ContractsClients;

public sealed class InMemoryContractsRepository
{
    public List<ContractRecord> GetAll()
    {
        const string sql = """
            select
                c.contract_id,
                c.contract_number,
                c.contract_date,
                c.customer_id,
                cust.org_name as customer_name,
                c.executor_id,
                exec.org_name as executor_name,
                c.type_id,
                ct.type_name,
                c.stage_id,
                es.stage_name,
                c.vat_rate_id,
                coalesce(vr.rate_percent, 0) as rate_percent,
                coalesce(vr.description, '') as vat_description,
                c.role_id,
                cr.role_name,
                c.execution_date,
                coalesce(c.topic, '') as topic,
                coalesce(c.notes, '') as notes,
                c.total_amount,
                c.created_at,
                c.updated_at
            from contracts c
            join organizations cust on cust.org_id = c.customer_id
            join organizations exec on exec.org_id = c.executor_id
            join contract_types ct on ct.type_id = c.type_id
            join execution_stages es on es.stage_id = c.stage_id
            join vat_rates vr on vr.rate_id = c.vat_rate_id
            join contract_roles cr on cr.role_id = c.role_id
            order by c.contract_date desc, c.contract_id desc;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<ContractRecord> contracts = [];
        while (reader.Read())
        {
            contracts.Add(ReadContract(reader));
        }

        return contracts;
    }

    public List<ContractStageRecord> GetStages(int contractId)
    {
        const string sql = """
            select
                cs.contract_id,
                cs.stage_number,
                cs.stage_id,
                es.stage_name,
                cs.planned_date,
                cs.actual_date,
                cs.amount,
                cs.advance_amount,
                coalesce(cs.topic, '') as topic,
                coalesce(cs.notes, '') as notes
            from contract_stages cs
            join execution_stages es on es.stage_id = cs.stage_id
            where cs.contract_id = @contract_id
            order by cs.stage_number;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@contract_id", contractId);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<ContractStageRecord> stages = [];
        while (reader.Read())
        {
            stages.Add(new ContractStageRecord
            {
                ContractId = DatabaseConnectionFactory.GetInt32(reader, "contract_id"),
                StageNumber = DatabaseConnectionFactory.GetInt32(reader, "stage_number"),
                StageId = DatabaseConnectionFactory.GetInt32(reader, "stage_id"),
                StageName = DatabaseConnectionFactory.GetString(reader, "stage_name"),
                PlannedDate = DatabaseConnectionFactory.GetDateTime(reader, "planned_date"),
                ActualDate = DatabaseConnectionFactory.GetNullableDateTime(reader, "actual_date"),
                Amount = DatabaseConnectionFactory.GetDecimal(reader, "amount"),
                AdvanceAmount = DatabaseConnectionFactory.GetDecimal(reader, "advance_amount"),
                Topic = DatabaseConnectionFactory.GetString(reader, "topic"),
                Notes = DatabaseConnectionFactory.GetString(reader, "notes")
            });
        }

        return stages;
    }

    public ContractReferenceData GetReferenceData()
    {
        return new ContractReferenceData(
            new InMemoryOrganizationsRepository().GetAll(),
            new InMemoryContractTypesRepository().GetAll(),
            new InMemoryExecutionStagesRepository().GetAll(),
            new InMemoryVatRatesRepository().GetAll(),
            new InMemoryContractRolesRepository().GetAll());
    }

    public int Add(ContractRecord contract, IEnumerable<ContractStageRecord> stages)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlTransaction transaction = connection.BeginTransaction();

        try
        {
            SyncContractIdSequence(connection, transaction);

            const string contractSql = """
                insert into contracts
                    (contract_number, contract_date, customer_id, executor_id, type_id, stage_id, vat_rate_id, role_id, execution_date, topic, notes, total_amount)
                values
                    (@contract_number, @contract_date, @customer_id, @executor_id, @type_id, @stage_id, @vat_rate_id, @role_id, @execution_date, nullif(@topic, ''), nullif(@notes, ''), @total_amount)
                returning contract_id;
                """;

            using NpgsqlCommand contractCommand = new(contractSql, connection, transaction);
            FillContractParameters(contractCommand, contract);
            int contractId = Convert.ToInt32(contractCommand.ExecuteScalar());

            InsertStages(connection, transaction, contractId, stages);
            transaction.Commit();
            return contractId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Update(ContractRecord contract, IEnumerable<ContractStageRecord> stages)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string contractSql = """
                update contracts
                set
                    contract_number = @contract_number,
                    contract_date = @contract_date,
                    customer_id = @customer_id,
                    executor_id = @executor_id,
                    type_id = @type_id,
                    stage_id = @stage_id,
                    vat_rate_id = @vat_rate_id,
                    role_id = @role_id,
                    execution_date = @execution_date,
                    topic = nullif(@topic, ''),
                    notes = nullif(@notes, ''),
                    total_amount = @total_amount
                where contract_id = @contract_id;
                """;

            using NpgsqlCommand contractCommand = new(contractSql, connection, transaction);
            FillContractParameters(contractCommand, contract);
            contractCommand.Parameters.AddWithValue("@contract_id", contract.ContractId);
            contractCommand.ExecuteNonQuery();

            using NpgsqlCommand deleteStages = new("delete from contract_stages where contract_id = @contract_id;", connection, transaction);
            deleteStages.Parameters.AddWithValue("@contract_id", contract.ContractId);
            deleteStages.ExecuteNonQuery();

            InsertStages(connection, transaction, contract.ContractId, stages);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Delete(int contractId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from contracts where contract_id = @contract_id;", connection);
        command.Parameters.AddWithValue("@contract_id", contractId);
        command.ExecuteNonQuery();
    }

    private static ContractRecord ReadContract(NpgsqlDataReader reader)
    {
        return new ContractRecord
        {
            ContractId = DatabaseConnectionFactory.GetInt32(reader, "contract_id"),
            ContractNumber = DatabaseConnectionFactory.GetString(reader, "contract_number"),
            ContractDate = DatabaseConnectionFactory.GetDateTime(reader, "contract_date"),
            CustomerId = DatabaseConnectionFactory.GetInt32(reader, "customer_id"),
            CustomerName = DatabaseConnectionFactory.GetString(reader, "customer_name"),
            ExecutorId = DatabaseConnectionFactory.GetInt32(reader, "executor_id"),
            ExecutorName = DatabaseConnectionFactory.GetString(reader, "executor_name"),
            ContractTypeId = DatabaseConnectionFactory.GetInt32(reader, "type_id"),
            ContractTypeName = DatabaseConnectionFactory.GetString(reader, "type_name"),
            StageId = DatabaseConnectionFactory.GetInt32(reader, "stage_id"),
            StageName = DatabaseConnectionFactory.GetString(reader, "stage_name"),
            VatRateId = DatabaseConnectionFactory.GetInt32(reader, "vat_rate_id"),
            VatRate = DatabaseConnectionFactory.GetDecimal(reader, "rate_percent"),
            VatRateDescription = DatabaseConnectionFactory.GetString(reader, "vat_description"),
            RoleId = DatabaseConnectionFactory.GetInt32(reader, "role_id"),
            RoleName = DatabaseConnectionFactory.GetString(reader, "role_name"),
            ExecutionDate = DatabaseConnectionFactory.GetNullableDateTime(reader, "execution_date"),
            Topic = DatabaseConnectionFactory.GetString(reader, "topic"),
            Notes = DatabaseConnectionFactory.GetString(reader, "notes"),
            Amount = DatabaseConnectionFactory.GetDecimal(reader, "total_amount"),
            CreatedAt = DatabaseConnectionFactory.GetDateTime(reader, "created_at"),
            UpdatedAt = DatabaseConnectionFactory.GetDateTime(reader, "updated_at")
        };
    }

    private static void FillContractParameters(NpgsqlCommand command, ContractRecord contract)
    {
        command.Parameters.AddWithValue("@contract_number", contract.ContractNumber);
        command.Parameters.AddWithValue("@contract_date", contract.ContractDate);
        command.Parameters.AddWithValue("@customer_id", contract.CustomerId);
        command.Parameters.AddWithValue("@executor_id", contract.ExecutorId);
        command.Parameters.AddWithValue("@type_id", contract.ContractTypeId);
        command.Parameters.AddWithValue("@stage_id", contract.StageId);
        command.Parameters.AddWithValue("@vat_rate_id", contract.VatRateId);
        command.Parameters.AddWithValue("@role_id", contract.RoleId);
        command.Parameters.AddWithValue("@execution_date", contract.ExecutionDate.HasValue ? contract.ExecutionDate.Value : DBNull.Value);
        command.Parameters.AddWithValue("@topic", contract.Topic ?? string.Empty);
        command.Parameters.AddWithValue("@notes", contract.Notes ?? string.Empty);
        command.Parameters.AddWithValue("@total_amount", contract.Amount);
    }

    private static void SyncContractIdSequence(NpgsqlConnection connection, NpgsqlTransaction transaction)
    {
        const string sql = """
            select setval(
                pg_get_serial_sequence('contracts', 'contract_id'),
                coalesce((select max(contract_id) from contracts), 0) + 1,
                false
            );
            """;

        using NpgsqlCommand command = new(sql, connection, transaction);
        command.ExecuteNonQuery();
    }

    private static void InsertStages(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int contractId,
        IEnumerable<ContractStageRecord> stages)
    {
        const string stageSql = """
            insert into contract_stages
                (contract_id, stage_number, stage_id, planned_date, actual_date, amount, advance_amount, topic, notes)
            values
                (@contract_id, @stage_number, @stage_id, @planned_date, @actual_date, @amount, @advance_amount, nullif(@topic, ''), nullif(@notes, ''));
            """;

        foreach (ContractStageRecord stage in stages.OrderBy(x => x.StageNumber))
        {
            using NpgsqlCommand stageCommand = new(stageSql, connection, transaction);
            stageCommand.Parameters.AddWithValue("@contract_id", contractId);
            stageCommand.Parameters.AddWithValue("@stage_number", stage.StageNumber);
            stageCommand.Parameters.AddWithValue("@stage_id", stage.StageId);
            stageCommand.Parameters.AddWithValue("@planned_date", stage.PlannedDate);
            stageCommand.Parameters.AddWithValue("@actual_date", stage.ActualDate.HasValue ? stage.ActualDate.Value : DBNull.Value);
            stageCommand.Parameters.AddWithValue("@amount", stage.Amount);
            stageCommand.Parameters.AddWithValue("@advance_amount", stage.AdvanceAmount);
            stageCommand.Parameters.AddWithValue("@topic", stage.Topic ?? string.Empty);
            stageCommand.Parameters.AddWithValue("@notes", stage.Notes ?? string.Empty);
            stageCommand.ExecuteNonQuery();
        }
    }
}

public sealed record ContractReferenceData(
    List<OrganizationRecord> Organizations,
    List<ContractTypeRecord> ContractTypes,
    List<ExecutionStageRecord> ExecutionStages,
    List<VatRateRecord> VatRates,
    List<ContractRoleRecord> ContractRoles);
