namespace ContractsClients;

public sealed class ContractStageRecord
{
    public int ContractId { get; set; }
    public int StageNumber { get; set; }
    public int StageId { get; set; }
    public string StageName { get; set; } = string.Empty;
    public DateTime PlannedDate { get; set; }
    public DateTime? ActualDate { get; set; }
    public decimal Amount { get; set; }
    public decimal AdvanceAmount { get; set; }
    public string Topic { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime DueDate
    {
        get => PlannedDate;
        set => PlannedDate = value;
    }

    public ContractStageRecord Clone()
    {
        return (ContractStageRecord)MemberwiseClone();
    }
}
