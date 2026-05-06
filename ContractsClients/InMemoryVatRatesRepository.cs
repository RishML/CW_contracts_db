using Npgsql;

namespace ContractsClients;

public sealed class InMemoryVatRatesRepository
{
    public List<VatRateRecord> GetAll()
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "select rate_id, coalesce(rate_percent, 0) as rate_percent, coalesce(description, '') as description from vat_rates order by rate_percent, description;",
            connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<VatRateRecord> vatRates = [];
        while (reader.Read())
        {
            vatRates.Add(new VatRateRecord
            {
                VatRateId = DatabaseConnectionFactory.GetInt32(reader, "rate_id"),
                Rate = DatabaseConnectionFactory.GetDecimal(reader, "rate_percent"),
                Description = DatabaseConnectionFactory.GetString(reader, "description")
            });
        }

        return vatRates;
    }

    public int Add(VatRateRecord vatRate)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "insert into vat_rates (rate_percent, description) values (@rate, nullif(@description, '')) returning rate_id;",
            connection);
        command.Parameters.AddWithValue("@rate", vatRate.Rate);
        command.Parameters.AddWithValue("@description", vatRate.Description ?? string.Empty);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(VatRateRecord vatRate)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "update vat_rates set rate_percent = @rate, description = nullif(@description, '') where rate_id = @rate_id;",
            connection);
        command.Parameters.AddWithValue("@rate_id", vatRate.VatRateId);
        command.Parameters.AddWithValue("@rate", vatRate.Rate);
        command.Parameters.AddWithValue("@description", vatRate.Description ?? string.Empty);
        command.ExecuteNonQuery();
    }

    public void Delete(int vatRateId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from vat_rates where rate_id = @rate_id;", connection);
        command.Parameters.AddWithValue("@rate_id", vatRateId);
        command.ExecuteNonQuery();
    }
}
