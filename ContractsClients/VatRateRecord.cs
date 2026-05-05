namespace ContractsClients;

public sealed class VatRateRecord
{
    public int VatRateId { get; set; }
    public decimal Rate { get; set; }
    public string Description { get; set; } = string.Empty;

    public string Name => Rate == 0m && !string.IsNullOrWhiteSpace(Description) ? Description : $"{Rate:N2}%";

    public string DisplayName => string.IsNullOrWhiteSpace(Description) || Name == Description ? Name : $"{Name} - {Description}";

    public string SearchBlob => string.Join(' ', VatRateId, Rate, Description);

    public VatRateRecord Clone()
    {
        return (VatRateRecord)MemberwiseClone();
    }
}
