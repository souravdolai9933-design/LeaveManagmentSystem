using Dapper;
using LeaveManagmnetSystemNew.Connection;
using LeaveManagmnetSystemNew.Interfaces;
using LeaveManagmnetSystemNew.Models;
using Microsoft.AspNetCore.Connections;

namespace LeaveManagmnetSystemNew.Repository
{

    public class EmployeeRepository : IEmployeeRepository
    {

        private DbConnectionFactory _connectionFactory;

        // Dependency Injetion of DbConnectionFactory
        public EmployeeRepository(
           DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }



        //Get All Employees detail from Database
        public async Task<List<EmployeeMaster>> GetAllEmployees()
        {
            string query = "SELECT * FROM Employee_Master";

            using var connection = _connectionFactory.CreateConnection();

            var employees = await connection.QueryAsync<EmployeeMaster>(query);

            return employees.ToList();
        }

        public async Task<EmployeeMaster> GetEmployeeById(int employeeId)
        {
            string query = "SELECT * FROM Employee_Master WHERE EMPLOYEE_ID = @EmployeeId";

            using var connection = _connectionFactory.CreateConnection();

            var employee = await connection.QueryFirstOrDefaultAsync<EmployeeMaster>(query, new { EmployeeId = employeeId });

            return employee;
        }
        public async Task<LoginUser> lOGIN(string username, string password)
        {
            // Create Connection With DatabSE
            using var connection = _connectionFactory.CreateConnection();

            string QUERY = @"
            SELECT
       EL.EMPLOYEE_LOGIN_ID,
       EL.EMPLOYEE_ID,
       EL.EMPLOYEE_NAME,
       EL.USERNAME,
       EL.ROLE_ID,
       RM.ROLE_NAME
      FROM EMPLOYEE_LOGIN EL
     JOIN ROLE_MASTER RM ON EL.ROLE_ID = RM.ROLE_ID
     WHERE EL.USERNAME = @Username AND EL.PASSWORD = @Password
    AND EL.ACTIVE = 1 AND RM.ACTIVE = 1";

#pragma warning disable CS8603 // Possible null reference return.
            return await connection.QueryFirstOrDefaultAsync<LoginUser>(
                QUERY, new { Username = username, Password = password }
                );
#pragma warning restore CS8603 // Possible null reference return.
        }



    }
}