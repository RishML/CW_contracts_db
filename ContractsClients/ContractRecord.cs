namespace ContractsClients;

public sealed class ContractRecord
{
    public int ContractId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public DateTime ContractDate { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int ExecutorId { get; set; }
    public string ExecutorName { get; set; } = string.Empty;
    public int ContractTypeId { get; set; }
    public string ContractTypeName { get; set; } = string.Empty;
    public int StageId { get; set; }
    public string StageName { get; set; } = string.Empty;
    public int VatRateId { get; set; }
    public decimal VatRate { get; set; }
    public string VatRateDescription { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public DateTime? ExecutionDate { get; set; }
    public string Topic { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public DateTime SignDate
    {
        get => ContractDate;
        set => ContractDate = value;
    }

    public DateTime DueDate
    {
        get => ExecutionDate ?? ContractDate;
        set => ExecutionDate = value;
    }

    public bool IsOverdue =>
        ExecutionDate.HasValue &&
        ExecutionDate.Value.Date < DateTime.Today &&
        !string.Equals(StageName, "Завершен", StringComparison.CurrentCultureIgnoreCase) &&
        !string.Equals(StageName, "Исполнен", StringComparison.CurrentCultureIgnoreCase);

    public string SearchBlob =>
        string.Join(
            ' ',
            ContractId,
            ContractNumber,
            Topic,
            CustomerName,
            ExecutorName,
            ContractTypeName,
            StageName,
            RoleName,
            Notes);

    public string DisplayName => string.IsNullOrWhiteSpace(Topic) ? ContractNumber : $"{ContractNumber} - {Topic}";

    public ContractRecord Clone()
    {
        return (ContractRecord)MemberwiseClone();
    }
}
