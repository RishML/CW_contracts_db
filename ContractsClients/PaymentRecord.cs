namespace ContractsClients;

public sealed class PaymentRecord
{
    public int PaymentId { get; set; }
    public int ContractId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public string ContractTitle { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public int PaymentTypeId { get; set; }
    public string PaymentTypeName { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime? DocumentDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public string SearchBlob =>
        string.Join(' ', PaymentId, ContractId, ContractNumber, ContractTitle, CustomerName, PaymentTypeName, DocumentNumber, Notes);

    public PaymentRecord Clone()
    {
        return (PaymentRecord)MemberwiseClone();
    }
}
