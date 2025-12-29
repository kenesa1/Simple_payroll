public class LoggingHandler :
    IEventHandler<HoursLoggedEvent>,
    IEventHandler<PayrollCalculatedEvent>,
    IEventHandler<TaxDeductionAppliedEvent>
{
    public async Task HandleAsync(HoursLoggedEvent e)
    {
        Console.WriteLine("Hours logged event triggered");
        await Task.CompletedTask;
    }

    public async Task HandleAsync(PayrollCalculatedEvent e)
    {
        Console.WriteLine("Payroll calculated event triggered");
        await Task.CompletedTask;
    }

    public async Task HandleAsync(TaxDeductionAppliedEvent e)
    {
        Console.WriteLine("Tax deduction applied event triggered");
        await Task.CompletedTask;
    }
}
