using Npgsql;

namespace ContractsClients;

public sealed class InMemoryPaymentTypesRepository
{
    public List<PaymentTypeRecord> GetAll()
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("select payment_type_id, payment_type_name from payment_types order by payment_type_name;", connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<PaymentTypeRecord> paymentTypes = [];
        while (reader.Read())
        {
            paymentTypes.Add(new PaymentTypeRecord
            {
                PaymentTypeId = DatabaseConnectionFactory.GetInt32(reader, "payment_type_id"),
                Name = DatabaseConnectionFactory.GetString(reader, "payment_type_name")
            });
        }

        return paymentTypes;
    }

    public int Add(PaymentTypeRecord paymentType)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "insert into payment_types (payment_type_name) values (@name) returning payment_type_id;",
            connection);
        command.Parameters.AddWithValue("@name", paymentType.Name);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(PaymentTypeRecord paymentType)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(
            "update payment_types set payment_type_name = @name where payment_type_id = @payment_type_id;",
            connection);
        command.Parameters.AddWithValue("@payment_type_id", paymentType.PaymentTypeId);
        command.Parameters.AddWithValue("@name", paymentType.Name);
        command.ExecuteNonQuery();
    }

    public void Delete(int paymentTypeId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from payment_types where payment_type_id = @payment_type_id;", connection);
        command.Parameters.AddWithValue("@payment_type_id", paymentTypeId);
        command.ExecuteNonQuery();
    }
}
