public record TaxDeductionAppliedEvent(
    int EmployeeId,
    double NetPay
) : IEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
