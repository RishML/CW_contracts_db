namespace ContractsClients;

public sealed class OrganizationRecord
{
    public int OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Kpp { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public string Bank { get; set; } = string.Empty;
    public string SettlementAccount { get; set; } = string.Empty;
    public string CorrespondentAccount { get; set; } = string.Empty;
    public string Bic { get; set; } = string.Empty;
    public string Okonkh { get; set; } = string.Empty;
    public string Okpo { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public string SearchBlob =>
        string.Join(' ', Name, Inn, Kpp, Address, Phone, Fax, Bank, SettlementAccount, CorrespondentAccount, Bic, Okonkh, Okpo);

    public string DisplayName => Name;

    public OrganizationRecord Clone()
    {
        return (OrganizationRecord)MemberwiseClone();
    }
}
