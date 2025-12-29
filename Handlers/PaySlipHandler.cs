public class PayslipHandler
    : IEventHandler<TaxDeductionAppliedEvent>
{
    public async Task HandleAsync(TaxDeductionAppliedEvent @event)
    {
        Console.WriteLine(
            $"Payslip generated for Employee {@event.EmployeeId}. Net Pay: {@event.NetPay}"
        );

        await Task.CompletedTask;
    }
}
