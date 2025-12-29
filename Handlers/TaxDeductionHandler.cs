public class TaxDeductionHandler
    : IEventHandler<PayrollCalculatedEvent>
{
    private readonly IEventBus _eventBus;

    public TaxDeductionHandler(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public async Task HandleAsync(PayrollCalculatedEvent @event)
    {
        double tax = @event.GrossPay * 0.15;
        double netPay = @event.GrossPay - tax;

        await _eventBus.PublishAsync(
            new TaxDeductionAppliedEvent(@event.EmployeeId, netPay)
        );
    }
}
