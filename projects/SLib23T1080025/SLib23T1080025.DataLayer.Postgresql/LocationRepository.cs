using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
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
        public async Task<IEnumerable<LocationDTO>> SearchAsync(string? search, string? sort)
        {
            var orderBy = sort switch
            {
                "usage" => "\"UsageCount\" DESC, loc.\"LocationName\" ASC",
                "status" => "loc.\"IsActive\" DESC, loc.\"LocationName\" ASC",
                "newest" => "loc.\"LocationId\" DESC",
                "name-desc" => "loc.\"LocationName\" DESC",
                _ => "loc.\"LocationName\" ASC"
            };
            var sql = $@"
                SELECT loc.""LocationId"", loc.""LocationCode"", loc.""LocationName"", loc.""Floor"", loc.""Room"", loc.""Shelf"", loc.""Description"", loc.""IsActive"",
                       COUNT(DISTINCT bc.""BookCopyId"") AS ""UsageCount"",
                       COUNT(DISTINCT CASE WHEN bc.""CopyStatus"" = 'Available' THEN bc.""BookCopyId"" END) AS ""SecondaryUsageCount""
                FROM ""Locations"" loc
                LEFT JOIN ""BookCopies"" bc ON bc.""LocationId"" = loc.""LocationId""
                WHERE (@Search = '' OR loc.""LocationCode"" ILIKE @Pattern OR loc.""LocationName"" ILIKE @Pattern OR loc.""Floor"" ILIKE @Pattern OR loc.""Room"" ILIKE @Pattern OR loc.""Shelf"" ILIKE @Pattern OR loc.""Description"" ILIKE @Pattern OR CAST(loc.""LocationId"" AS text) = @Search)
                GROUP BY loc.""LocationId"", loc.""LocationCode"", loc.""LocationName"", loc.""Floor"", loc.""Room"", loc.""Shelf"", loc.""Description"", loc.""IsActive""
                ORDER BY {orderBy};";
            using var connection = _dbHelper.GetConnection();
            var keyword = search?.Trim() ?? string.Empty;
            return await connection.QueryAsync<LocationDTO>(sql, new { Search = keyword, Pattern = "%" + keyword + "%" });
        }

        public async Task<int> UsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT bc.""BookCopyId"")
                FROM ""Locations"" loc
                LEFT JOIN ""BookCopies"" bc ON bc.""LocationId"" = loc.""LocationId""
                WHERE loc.""LocationId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

        public async Task<int> SecondaryUsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT CASE WHEN bc.""CopyStatus"" = 'Available' THEN bc.""BookCopyId"" END)
                FROM ""Locations"" loc
                LEFT JOIN ""BookCopies"" bc ON bc.""LocationId"" = loc.""LocationId""
                WHERE loc.""LocationId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

    }
}
