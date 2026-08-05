using Dapper;
using LeaveManagmnetSystemNew.Connection;
using LeaveManagmnetSystemNew.Dto;
using LeaveManagmnetSystemNew.Interfaces;
using LeaveManagmnetSystemNew.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;

namespace LeaveManagmnetSystemNew.Repository
{
    public class AdminRepository : IAdminRepository
    {

        private DbConnectionFactory _connectionFactory;

        // Dependency Injetion of DbConnectionFactory
        public AdminRepository(
           DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }



        // Get Admin Dashboard Data
        public async Task<(List<RecentEmployeeLeaveStatus> Employees, int TotalEmp, int PendingLeave, int ApprovedLeave, int RejectedLeave)> GetEmployeeDashboard()
        {
            try
            {
                using var connection = _connectionFactory.CreateConnection();

                using var multi = await connection.QueryMultipleAsync(
                    "SP_GetEmployeeDashboard",
                    commandType: CommandType.StoredProcedure
                );

                var employees = (await multi.ReadAsync<RecentEmployeeLeaveStatus>()).ToList();

                // The GridReader is disposed when all result sets have been consumed
                // so guard each subsequent read. If the stored procedure returns fewer
                // result sets than expected, return sensible defaults instead of
                // throwing ObjectDisposedException.
                int totalEmp = !multi.IsConsumed ? await multi.ReadFirstOrDefaultAsync<int>() : 0;
                int pendingLeave = !multi.IsConsumed ? await multi.ReadFirstOrDefaultAsync<int>() : 0;
                int approvedLeave = !multi.IsConsumed ? await multi.ReadFirstOrDefaultAsync<int>() : 0;
                int rejectedLeave = !multi.IsConsumed ? await multi.ReadFirstOrDefaultAsync<int>() : 0;

                return (employees, totalEmp, pendingLeave, approvedLeave, rejectedLeave);
            }
            catch (IOException ex)
            {
                // Visual Studio Output window / Debug console
                System.Diagnostics.Debug.WriteLine("Database error occurred:");
                System.Diagnostics.Debug.WriteLine(ex.Message);

                // Again throw to controller/service
                throw;
            }
        }
         public void Dispose()
    {
        throw new NotImplementedException();
    }



        public async Task<List<EmployeeMaster>> GetAllEmployees()
        {

            using var connection = _connectionFactory.CreateConnection();



            using var allEmployeeList = await connection.QueryMultipleAsync(
                "sp_get_allemployee_details",
                commandType: CommandType.StoredProcedure
            );


            Console.WriteLine("Employee Object Get sucessfully");



            return (await allEmployeeList.ReadAsync<EmployeeMaster>()).ToList();

        }     
            
        }

    }

