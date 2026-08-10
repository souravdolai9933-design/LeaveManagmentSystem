using LeaveManagmnetSystemNew.Models;

namespace LeaveManagmnetSystemNew.Interfaces
{
    public interface IEmployeeRepository
    {
        // Get All Employee
        Task<List<EmployeeMaster>> GetAllEmployees();

        //lOGIN Methode
         Task<LoginUser> lOGIN(string username, string password);
         Task<EmployeeMaster> GetEmployeeById(int employeeId);
    }
}
