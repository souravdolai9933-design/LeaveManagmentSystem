namespace LeaveManagmnetSystemNew.Exception
{
    public class LeaveTypeNotFoundException : IOException
    {
        public LeaveTypeNotFoundException(string message) : base(message)
        {
        }
    }
}