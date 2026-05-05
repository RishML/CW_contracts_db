namespace ContractsClients;

public sealed class ContractTypeRecord
{
    public int ContractTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string SearchBlob => string.Join(' ', ContractTypeId, Name, Description);

    public string DisplayName => Name;

    public ContractTypeRecord Clone()
    {
        return (ContractTypeRecord)MemberwiseClone();
    }
}
