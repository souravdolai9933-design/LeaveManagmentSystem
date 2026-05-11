namespace LeaveManagmnetSystemNew.Exception
{
    public class RoleNotAuthorizedException : IOException
    {
        public RoleNotAuthorizedException(string message) : base(message)
        {
        }
    }
}