namespace LeaveManagmnetSystemNew.Exception
{
    public class LeaveAlreadyApprovedException : IOException
    {
        public LeaveAlreadyApprovedException(string message) : base(message)
        {
        }
    }
}
