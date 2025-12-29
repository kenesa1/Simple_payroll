[ApiController]
[Route("api/payroll")]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService _payrollService;

    public PayrollController(IPayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    [HttpPost("log-hours")]
    public async Task<IActionResult> LogHours(
        int employeeId,
        double hoursWorked)
    {
        await _payrollService.LogHoursAsync(employeeId, hoursWorked);
        return Ok("Payroll processed successfully");
    }
}
