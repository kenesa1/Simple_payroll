public class PayrollService : IPayrollService
{
    private readonly IEventBus _eventBus;

    public PayrollService(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public async Task LogHoursAsync(int employeeId, double hoursWorked)
    {
        await _eventBus.PublishAsync(
            new HoursLoggedEvent(employeeId, hoursWorked)
        );
    }
}
