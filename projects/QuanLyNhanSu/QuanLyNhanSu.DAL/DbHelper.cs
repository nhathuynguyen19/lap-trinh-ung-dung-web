using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace QuanLyNhanSu.DAL
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public SqlConnection GetConnection() => new SqlConnection(_connectionString);

    }
}
