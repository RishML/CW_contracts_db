using Npgsql;

namespace ContractsClients;

public sealed class InMemoryExecutionStagesRepository
{
    public List<ExecutionStageRecord> GetAll()
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "select stage_id, stage_name, coalesce(description, '') as description from execution_stages order by stage_name;",
            connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<ExecutionStageRecord> stages = [];
        while (reader.Read())
        {
            stages.Add(new ExecutionStageRecord
            {
                ExecutionStageId = DatabaseConnectionFactory.GetInt32(reader, "stage_id"),
                Name = DatabaseConnectionFactory.GetString(reader, "stage_name"),
                Description = DatabaseConnectionFactory.GetString(reader, "description")
            });
        }

        return stages;
    }

    public int Add(ExecutionStageRecord stage)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "insert into execution_stages (stage_name, description) values (@name, nullif(@description, '')) returning stage_id;",
            connection);
        command.Parameters.AddWithValue("@name", stage.Name);
        command.Parameters.AddWithValue("@description", stage.Description ?? string.Empty);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(ExecutionStageRecord stage)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "update execution_stages set stage_name = @name, description = nullif(@description, '') where stage_id = @stage_id;",
            connection);
        command.Parameters.AddWithValue("@stage_id", stage.ExecutionStageId);
        command.Parameters.AddWithValue("@name", stage.Name);
        command.Parameters.AddWithValue("@description", stage.Description ?? string.Empty);
        command.ExecuteNonQuery();
    }

    public void Delete(int stageId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from execution_stages where stage_id = @stage_id;", connection);
        command.Parameters.AddWithValue("@stage_id", stageId);
        command.ExecuteNonQuery();
    }
}
