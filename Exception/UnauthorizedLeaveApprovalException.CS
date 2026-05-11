namespace LeaveManagmnetSystemNew.Exception
{
    public class UnauthorizedLeaveApprovalException : IOException
    {
        public UnauthorizedLeaveApprovalException(string message) : base(message)
        {
        }
    }
}