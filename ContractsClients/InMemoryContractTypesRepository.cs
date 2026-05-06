using Npgsql;

namespace ContractsClients;

public sealed class InMemoryContractTypesRepository
{
    public List<ContractTypeRecord> GetAll()
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("select type_id, type_name, coalesce(description, '') as description from contract_types order by type_name;", connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<ContractTypeRecord> contractTypes = [];
        while (reader.Read())
        {
            contractTypes.Add(new ContractTypeRecord
            {
                ContractTypeId = DatabaseConnectionFactory.GetInt32(reader, "type_id"),
                Name = DatabaseConnectionFactory.GetString(reader, "type_name"),
                Description = DatabaseConnectionFactory.GetString(reader, "description")
            });
        }

        return contractTypes;
    }

    public int Add(ContractTypeRecord contractType)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "insert into contract_types (type_name, description) values (@name, nullif(@description, '')) returning type_id;",
            connection);
        command.Parameters.AddWithValue("@name", contractType.Name);
        command.Parameters.AddWithValue("@description", contractType.Description ?? string.Empty);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(ContractTypeRecord contractType)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "update contract_types set type_name = @name, description = nullif(@description, '') where type_id = @type_id;",
            connection);
        command.Parameters.AddWithValue("@type_id", contractType.ContractTypeId);
        command.Parameters.AddWithValue("@name", contractType.Name);
        command.Parameters.AddWithValue("@description", contractType.Description ?? string.Empty);
        command.ExecuteNonQuery();
    }

    public void Delete(int contractTypeId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from contract_types where type_id = @type_id;", connection);
        command.Parameters.AddWithValue("@type_id", contractTypeId);
        command.ExecuteNonQuery();
    }
}
