namespace LeaveManagmnetSystemNew.Exception
{
    public class LeaveAlreadyRejectedException : IOException
    {
        public LeaveAlreadyRejectedException(string message) : base(message)
        {
        }
    }
}
