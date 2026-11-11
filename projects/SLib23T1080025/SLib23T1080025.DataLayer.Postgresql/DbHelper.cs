using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Lớp tiện ích quản lý và khởi tạo kết nối cơ sở dữ liệu PostgreSQL.
    /// </summary>
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        /// <summary>
        /// Tạo và trả về một phiên bản IDbConnection tới PostgreSQL.
        /// </summary>
        public IDbConnection GetConnection() => new NpgsqlConnection(_connectionString);
    }
}
