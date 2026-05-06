using Npgsql;

namespace ContractsClients;

public sealed class InMemoryOrganizationsRepository
{
    public List<OrganizationRecord> GetAll()
    {
        const string sql = """
            select
                org_id,
                org_name,
                inn,
                coalesce(kpp, '') as kpp,
                coalesce(address, '') as address,
                coalesce(phone, '') as phone,
                coalesce(fax, '') as fax,
                coalesce(bank_name, '') as bank_name,
                coalesce(bank_account, '') as bank_account,
                coalesce(corr_account, '') as corr_account,
                coalesce(bik, '') as bik,
                coalesce(okonh, '') as okonh,
                coalesce(okpo, '') as okpo,
                created_at
            from organizations
            order by org_name;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        using NpgsqlDataReader reader = command.ExecuteReader();

        List<OrganizationRecord> organizations = [];
        while (reader.Read())
        {
            organizations.Add(new OrganizationRecord
            {
                OrganizationId = DatabaseConnectionFactory.GetInt32(reader, "org_id"),
                Name = DatabaseConnectionFactory.GetString(reader, "org_name"),
                Inn = DatabaseConnectionFactory.GetString(reader, "inn"),
                Kpp = DatabaseConnectionFactory.GetString(reader, "kpp"),
                Address = DatabaseConnectionFactory.GetString(reader, "address"),
                Phone = DatabaseConnectionFactory.GetString(reader, "phone"),
                Fax = DatabaseConnectionFactory.GetString(reader, "fax"),
                Bank = DatabaseConnectionFactory.GetString(reader, "bank_name"),
                SettlementAccount = DatabaseConnectionFactory.GetString(reader, "bank_account"),
                CorrespondentAccount = DatabaseConnectionFactory.GetString(reader, "corr_account"),
                Bic = DatabaseConnectionFactory.GetString(reader, "bik"),
                Okonkh = DatabaseConnectionFactory.GetString(reader, "okonh"),
                Okpo = DatabaseConnectionFactory.GetString(reader, "okpo"),
                CreatedAt = DatabaseConnectionFactory.GetDateTime(reader, "created_at")
            });
        }

        return organizations;
    }

    public int Add(OrganizationRecord organization)
    {
        const string sql = """
            insert into organizations
                (org_name, inn, kpp, address, phone, fax, bank_name, bank_account, corr_account, bik, okonh, okpo)
            values
                (@name, @inn, nullif(@kpp, ''), nullif(@address, ''), nullif(@phone, ''), nullif(@fax, ''),
                 nullif(@bank_name, ''), nullif(@bank_account, ''), nullif(@corr_account, ''), nullif(@bik, ''),
                 nullif(@okonh, ''), nullif(@okpo, ''))
            returning org_id;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        FillOrganizationParameters(command, organization);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(OrganizationRecord organization)
    {
        const string sql = """
            update organizations
            set
                org_name = @name,
                inn = @inn,
                kpp = nullif(@kpp, ''),
                address = nullif(@address, ''),
                phone = nullif(@phone, ''),
                fax = nullif(@fax, ''),
                bank_name = nullif(@bank_name, ''),
                bank_account = nullif(@bank_account, ''),
                corr_account = nullif(@corr_account, ''),
                bik = nullif(@bik, ''),
                okonh = nullif(@okonh, ''),
                okpo = nullif(@okpo, '')
            where org_id = @org_id;
            """;

        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new(sql, connection);
        FillOrganizationParameters(command, organization);
        command.Parameters.AddWithValue("@org_id", organization.OrganizationId);
        command.ExecuteNonQuery();
    }

    public void Delete(int organizationId)
    {
        using NpgsqlConnection connection = DatabaseConnectionFactory.CreateOpenConnection();
        using NpgsqlCommand command = new("delete from organizations where org_id = @org_id;", connection);
        command.Parameters.AddWithValue("@org_id", organizationId);
        command.ExecuteNonQuery();
    }

    private static void FillOrganizationParameters(NpgsqlCommand command, OrganizationRecord organization)
    {
        command.Parameters.AddWithValue("@name", organization.Name);
        command.Parameters.AddWithValue("@inn", organization.Inn);
        command.Parameters.AddWithValue("@kpp", organization.Kpp ?? string.Empty);
        command.Parameters.AddWithValue("@address", organization.Address ?? string.Empty);
        command.Parameters.AddWithValue("@phone", organization.Phone ?? string.Empty);
        command.Parameters.AddWithValue("@fax", organization.Fax ?? string.Empty);
        command.Parameters.AddWithValue("@bank_name", organization.Bank ?? string.Empty);
        command.Parameters.AddWithValue("@bank_account", organization.SettlementAccount ?? string.Empty);
        command.Parameters.AddWithValue("@corr_account", organization.CorrespondentAccount ?? string.Empty);
        command.Parameters.AddWithValue("@bik", organization.Bic ?? string.Empty);
        command.Parameters.AddWithValue("@okonh", organization.Okonkh ?? string.Empty);
        command.Parameters.AddWithValue("@okpo", organization.Okpo ?? string.Empty);
    }
}
