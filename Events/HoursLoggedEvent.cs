public record HoursLoggedEvent(
    int EmployeeId,
    double HoursWorked
) : IEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
