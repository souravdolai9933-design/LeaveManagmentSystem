using LeaveManagmnetSystemNew.Dto;
using LeaveManagmnetSystemNew.Exception;
using LeaveManagmnetSystemNew.Models;

namespace LeaveManagmnetSystemNew.Interfaces
{
    public interface IAdminRepository
    {

 Task<(
                     List<RecentEmployeeLeaveStatus> Employees,
                     int TotalEmp,
                     int PendingLeave,
                     int ApprovedLeave,
                     int RejectedLeave
                 )
             >
             GetEmployeeDashboard();

        // Get All EmploYEE Details
        Task<List<EmployeeMaster>> GetAllEmployees();



    }
   
}
