namespace LeaveManagmnetSystemNew.Exception
{
    public class DuplicateEmployeeException : IOException
    {
        public DuplicateEmployeeException(string message) : base(message)
        {
        }
    }
}