namespace LeaveManagmnetSystemNew.Exception
{
    public class InvalidLeaveDateException : IOException
    {
        public InvalidLeaveDateException(string message) : base(message)
        {
        }
    }
}