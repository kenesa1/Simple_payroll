public record PayrollCalculatedEvent(
    int EmployeeId,
    double GrossPay
) : IEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
