namespace ContractsClients;

public sealed class ContractRoleRecord
{
    public int ContractRoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string SearchBlob => string.Join(' ', ContractRoleId, Name, Description);

    public string DisplayName => Name;

    public ContractRoleRecord Clone()
    {
        return (ContractRoleRecord)MemberwiseClone();
    }
}
