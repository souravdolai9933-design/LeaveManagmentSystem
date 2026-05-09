using Microsoft.Data.SqlClient;
using System.Data;

namespace LeaveManagmnetSystemNew.Connection
{
    public class DbConnectionFactory
    {
        private readonly IConfiguration _configuration;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Create Connection With Database
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("MyDbConnection")
            );
        }
    }
}