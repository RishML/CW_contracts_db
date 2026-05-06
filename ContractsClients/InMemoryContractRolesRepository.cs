using Npgsql;

namespace ContractsClients;

public sealed class InMemoryContractRolesRepository
{
    public List<ContractRoleRecord> GetAll()
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "select role_id, role_name, coalesce(role_description, '') as role_description from contract_roles order by role_name;",
            connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<ContractRoleRecord> roles = [];
        while (reader.Read())
        {
            roles.Add(new ContractRoleRecord
            {
                ContractRoleId = DatabaseConnectionFactory.GetInt32(reader, "role_id"),
                Name = DatabaseConnectionFactory.GetString(reader, "role_name"),
                Description = DatabaseConnectionFactory.GetString(reader, "role_description")
            });
        }

        return roles;
    }

    public int Add(ContractRoleRecord role)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "insert into contract_roles (role_name, role_description) values (@name, nullif(@description, '')) returning role_id;",
            connection);
        command.Parameters.AddWithValue("@name", role.Name);
        command.Parameters.AddWithValue("@description", role.Description ?? string.Empty);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(ContractRoleRecord role)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "update contract_roles set role_name = @name, role_description = nullif(@description, '') where role_id = @role_id;",
            connection);
        command.Parameters.AddWithValue("@role_id", role.ContractRoleId);
        command.Parameters.AddWithValue("@name", role.Name);
        command.Parameters.AddWithValue("@description", role.Description ?? string.Empty);
        command.ExecuteNonQuery();
    }

    public void Delete(int roleId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from contract_roles where role_id = @role_id;", connection);
        command.Parameters.AddWithValue("@role_id", roleId);
        command.ExecuteNonQuery();
    }
}
