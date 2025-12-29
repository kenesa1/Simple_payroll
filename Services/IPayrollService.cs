public interface IPayrollService
{
    Task LogHoursAsync(int employeeId, double hoursWorked);
}
