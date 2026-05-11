namespace LeaveManagmnetSystemNew.Exception
{
    public class EmployeeNotFoundException : IOException
    {
        public EmployeeNotFoundException(string message) : base(message)
        {
        }
    }
}
