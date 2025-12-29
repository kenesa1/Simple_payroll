public class PayrollCalculationHandler
    : IEventHandler<HoursLoggedEvent>
{
    private readonly IEventBus _eventBus;

    public PayrollCalculationHandler(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public async Task HandleAsync(HoursLoggedEvent @event)
    {
        double hourlyRate = 100;
        double grossPay = hourlyRate * @event.HoursWorked;

        await _eventBus.PublishAsync(
            new PayrollCalculatedEvent(@event.EmployeeId, grossPay)
        );
    }
}
