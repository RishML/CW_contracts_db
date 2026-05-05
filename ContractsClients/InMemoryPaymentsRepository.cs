using Npgsql;

namespace ContractsClients;

public sealed class InMemoryPaymentsRepository
{
    public List<PaymentRecord> GetAll()
    {
        const string sql = """
            select
                p.payment_id,
                p.contract_id,
                c.contract_number,
                coalesce(c.topic, '') as contract_topic,
                coalesce(cust.org_name, '') as customer_name,
                p.payment_type_id,
                pt.payment_type_name,
                p.payment_date,
                p.amount,
                coalesce(p.document_number, '') as document_number,
                p.document_date,
                coalesce(p.notes, '') as notes,
                p.created_at
            from payments p
            join contracts c on c.contract_id = p.contract_id
            left join organizations cust on cust.org_id = c.customer_id
            join payment_types pt on pt.payment_type_id = p.payment_type_id
            order by p.payment_date desc, p.payment_id desc;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<PaymentRecord> payments = [];
        while (reader.Read())
        {
            string contractNumber = DatabaseConnectionFactory.GetString(reader, "contract_number");
            string topic = DatabaseConnectionFactory.GetString(reader, "contract_topic");

            payments.Add(new PaymentRecord
            {
                PaymentId = DatabaseConnectionFactory.GetInt32(reader, "payment_id"),
                ContractId = DatabaseConnectionFactory.GetInt32(reader, "contract_id"),
                ContractNumber = contractNumber,
                ContractTitle = string.IsNullOrWhiteSpace(topic) ? contractNumber : $"{contractNumber} - {topic}",
                CustomerName = DatabaseConnectionFactory.GetString(reader, "customer_name"),
                PaymentTypeId = DatabaseConnectionFactory.GetInt32(reader, "payment_type_id"),
                PaymentTypeName = DatabaseConnectionFactory.GetString(reader, "payment_type_name"),
                PaymentDate = DatabaseConnectionFactory.GetDateTime(reader, "payment_date"),
                Amount = DatabaseConnectionFactory.GetDecimal(reader, "amount"),
                DocumentNumber = DatabaseConnectionFactory.GetString(reader, "document_number"),
                DocumentDate = DatabaseConnectionFactory.GetNullableDateTime(reader, "document_date"),
                Notes = DatabaseConnectionFactory.GetString(reader, "notes"),
                CreatedAt = DatabaseConnectionFactory.GetDateTime(reader, "created_at")
            });
        }

        return payments;
    }

    public PaymentReferenceData GetReferenceData()
    {
        List<ContractRecord> contracts = new InMemoryContractsRepository().GetAll();
        List<PaymentTypeRecord> paymentTypes = new InMemoryPaymentTypesRepository().GetAll();
        return new PaymentReferenceData(contracts, paymentTypes);
    }

    public int Add(PaymentRecord payment)
    {
        const string sql = """
            insert into payments
                (contract_id, payment_date, amount, payment_type_id, document_number, document_date, notes)
            values
                (@contract_id, @payment_date, @amount, @payment_type_id, nullif(@document_number, ''), @document_date, nullif(@notes, ''))
            returning payment_id;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        FillPaymentParameters(command, payment);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(PaymentRecord payment)
    {
        const string sql = """
            update payments
            set
                contract_id = @contract_id,
                payment_date = @payment_date,
                amount = @amount,
                payment_type_id = @payment_type_id,
                document_number = nullif(@document_number, ''),
                document_date = @document_date,
                notes = nullif(@notes, '')
            where payment_id = @payment_id;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        FillPaymentParameters(command, payment);
        command.Parameters.AddWithValue("@payment_id", payment.PaymentId);
        command.ExecuteNonQuery();
    }

    public void Delete(int paymentId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from payments where payment_id = @payment_id;", connection);
        command.Parameters.AddWithValue("@payment_id", paymentId);
        command.ExecuteNonQuery();
    }

    private static void FillPaymentParameters(NpgsqlCommand command, PaymentRecord payment)
    {
        command.Parameters.AddWithValue("@contract_id", payment.ContractId);
        command.Parameters.AddWithValue("@payment_date", payment.PaymentDate);
        command.Parameters.AddWithValue("@amount", payment.Amount);
        command.Parameters.AddWithValue("@payment_type_id", payment.PaymentTypeId);
        command.Parameters.AddWithValue("@document_number", payment.DocumentNumber ?? string.Empty);
        command.Parameters.AddWithValue("@document_date", payment.DocumentDate.HasValue ? payment.DocumentDate.Value : DBNull.Value);
        command.Parameters.AddWithValue("@notes", payment.Notes ?? string.Empty);
    }
}

public sealed record PaymentReferenceData(
    List<ContractRecord> Contracts,
    List<PaymentTypeRecord> PaymentTypes);
