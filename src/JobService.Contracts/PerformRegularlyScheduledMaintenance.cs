namespace JobService.Contracts;

public record PerformRegularlyScheduledMaintenance
{
    public int ID { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Address { get; init; }
    public bool CompleteFailure { get; init; }

}