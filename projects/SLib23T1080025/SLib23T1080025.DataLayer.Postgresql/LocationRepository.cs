using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu thực thể Vị trí lưu trữ (Locations) trên PostgreSQL sử dụng Dapper.
    /// </summary>
    public class LocationRepository : ILocationRepository
    {
        private readonly DbHelper _dbHelper;

        public LocationRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Location>> ListAsync()
        {
            const string sql = @"
                SELECT ""LocationId"", ""LocationCode"", ""LocationName"", ""Floor"", ""Room"", ""Shelf"", ""Description"", ""IsActive""
                FROM ""Locations""
                ORDER BY ""LocationId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Location>(sql);
        }

        public async Task<Location?> GetAsync(int id)
        {
            const string sql = @"
                SELECT ""LocationId"", ""LocationCode"", ""LocationName"", ""Floor"", ""Room"", ""Shelf"", ""Description"", ""IsActive""
                FROM ""Locations""
                WHERE ""LocationId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Location>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Location data)
        {
            const string sql = @"
                INSERT INTO ""Locations"" (""LocationCode"", ""LocationName"", ""Floor"", ""Room"", ""Shelf"", ""Description"", ""IsActive"")
                VALUES (@LocationCode, @LocationName, @Floor, @Room, @Shelf, @Description, @IsActive)
                RETURNING ""LocationId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Location data)
        {
            const string sql = @"
                UPDATE ""Locations""
                SET ""LocationCode"" = @LocationCode,
                    ""LocationName"" = @LocationName,
                    ""Floor"" = @Floor,
                    ""Room"" = @Room,
                    ""Shelf"" = @Shelf,
                    ""Description"" = @Description,
                    ""IsActive"" = @IsActive
                WHERE ""LocationId"" = @LocationId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Locations""
                WHERE ""LocationId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM ""BookCopies""
                WHERE ""LocationId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
