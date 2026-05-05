namespace ContractsClients;

public sealed class PaymentTypeRecord
{
    public int PaymentTypeId { get; set; }
    public string Name { get; set; } = string.Empty;

    public string SearchBlob => string.Join(' ', PaymentTypeId, Name);

    public string DisplayName => Name;

    public PaymentTypeRecord Clone()
    {
        return (PaymentTypeRecord)MemberwiseClone();
    }
}
