using LeaveManagmnetSystemNew.Helper;
using LeaveManagmnetSystemNew.Interfaces;
using LeaveManagmnetSystemNew.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace LeaveManagmnetSystemNew.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository
           _employeeRepository;

        private readonly JwtHelper _jwtHelper;

        // Dependency Injection
        public EmployeeController(IEmployeeRepository employeeRepository,JwtHelper jwtHelper)
        {
            _employeeRepository = employeeRepository;
            _jwtHelper = jwtHelper;

        }

        public async Task<IActionResult> GetEmployeeById(int employeeId)
        {
            var employee = await _employeeRepository.GetEmployeeById(employeeId);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }    

        [HttpGet]
        public async Task<ViewResult> GetAllEmployee()
        {
            var employees = await _employeeRepository.GetAllEmployees();
            return View(employees);
        }

        [HttpGet]


        [AllowAnonymous]
        [HttpGet]
        public async Task<ViewResult> GetLogin(LoginModel m1)
        {

            return View();

        }


        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> LoginUser(LoginModel log)
        {
            var user = await _employeeRepository.lOGIN(log.UserName, log.Password);

            // If user is null, it means the login credentials are invalid
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";

                return RedirectToAction("GetLogin", "Employee");
            }

            // Generate Jwt Token
            string token = _jwtHelper.GenerateJwtToken(user);

            // Store Token Into Session
            HttpContext.Session.SetString("JWToken", token);
            HttpContext.Session.SetString("Employee_ID", user.Employee_ID.ToString());
            HttpContext.Session.SetString("Employee_Name", user.Employee_Name);
            HttpContext.Session.SetString("Role", user.Role_Name);

            if (user.Role_Name == "Admin")
            {
                return RedirectToAction("GetDashboard", "Admin");
            }


            return View();


        }

        
    }
}
