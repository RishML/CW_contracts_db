namespace ContractsClients;

public sealed class ExecutionStageRecord
{
    public int ExecutionStageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string SearchBlob => string.Join(' ', ExecutionStageId, Name, Description);

    public string DisplayName => Name;

    public ExecutionStageRecord Clone()
    {
        return (ExecutionStageRecord)MemberwiseClone();
    }
}
