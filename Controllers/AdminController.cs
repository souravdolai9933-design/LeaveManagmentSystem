using LeaveManagmnetSystemNew.Helper;
using LeaveManagmnetSystemNew.Interfaces;
using LeaveManagmnetSystemNew.Models;
using LeaveManagmnetSystemNew.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagmnetSystemNew.Controllers
{
    public class AdminController : Controller
    {

         private readonly  IAdminRepository
                   _adminRepository;

        private readonly JwtHelper _jwtHelper;

        // Dependency Injection
        public AdminController(IAdminRepository adminRepository, JwtHelper jwtHelper)
        {
            _adminRepository = adminRepository;
            _jwtHelper = jwtHelper;
        }


        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                // Fetch All dashboard data 
                var dashboardData = await _adminRepository.GetEmployeeDashboard();


                // store tuples value in to database
                ViewBag.EmployeeList = dashboardData.Employees;

                ViewBag.TotalEmp = dashboardData.TotalEmp;
                ViewBag.pendingLeave = dashboardData.PendingLeave;
                ViewBag.ApprovalLeave = dashboardData.ApprovedLeave;
                ViewBag.RejectedLeave = dashboardData.RejectedLeave;


                return View();
            }
            catch (IOException ex) {

                System.Diagnostics.Debug.WriteLine(ex.Message);

                ViewBag.ErrorMessage = "Something went wrong while loading dashboard.";

                return View("Error");
            }
        }

        [HttpGet]
        public IActionResult GetAllEmployeeDetails()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetAllEmployeeDetailsJson()
        {
            return View();
        }
        [HttpGet]
        public void Disposing()
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        public async Task<JsonResult> GetAllEmployeeJson()
        {
            var allEmployeeDetails = await _adminRepository.GetAllEmployees();


            Console.WriteLine("Json Data --->"+allEmployeeDetails);

            return Json(allEmployeeDetails);
        }
    }
}
