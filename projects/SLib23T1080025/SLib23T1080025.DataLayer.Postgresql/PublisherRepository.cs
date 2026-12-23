using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu thực thể Nhà xuất bản (Publishers) trên PostgreSQL sử dụng Dapper.
    /// </summary>
    public class PublisherRepository : IPublisherRepository
    {
        private readonly DbHelper _dbHelper;

        public PublisherRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Publisher>> ListAsync()
        {
            const string sql = @"
                SELECT ""PublisherId"", ""PublisherName"", ""Address"", ""Phone"", ""Email"", ""Website"", ""IsActive"", ""CreatedAt""
                FROM ""Publishers""
                ORDER BY ""PublisherId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Publisher>(sql);
        }

        public async Task<Publisher?> GetAsync(int id)
        {
            const string sql = @"
                SELECT ""PublisherId"", ""PublisherName"", ""Address"", ""Phone"", ""Email"", ""Website"", ""IsActive"", ""CreatedAt""
                FROM ""Publishers""
                WHERE ""PublisherId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Publisher>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Publisher data)
        {
            const string sql = @"
                INSERT INTO ""Publishers"" (""PublisherName"", ""Address"", ""Phone"", ""Email"", ""Website"", ""IsActive"", ""CreatedAt"")
                VALUES (@PublisherName, @Address, @Phone, @Email, @Website, @IsActive, @CreatedAt)
                RETURNING ""PublisherId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Publisher data)
        {
            const string sql = @"
                UPDATE ""Publishers""
                SET ""PublisherName"" = @PublisherName,
                    ""Address"" = @Address,
                    ""Phone"" = @Phone,
                    ""Email"" = @Email,
                    ""Website"" = @Website,
                    ""IsActive"" = @IsActive
                WHERE ""PublisherId"" = @PublisherId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Publishers""
                WHERE ""PublisherId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM ""Books""
                WHERE ""PublisherId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
        public async Task<IEnumerable<PublisherDTO>> SearchAsync(string? search, string? sort)
        {
            var orderBy = sort switch
            {
                "usage" => "\"UsageCount\" DESC, p.\"PublisherName\" ASC",
                "status" => "p.\"IsActive\" DESC, p.\"PublisherName\" ASC",
                "newest" => "p.\"CreatedAt\" DESC",
                "name-desc" => "p.\"PublisherName\" DESC",
                _ => "p.\"PublisherName\" ASC"
            };
            var sql = $@"
                SELECT p.""PublisherId"", p.""PublisherName"", p.""Address"", p.""Phone"", p.""Email"", p.""Website"", p.""IsActive"", p.""CreatedAt"",
                       COUNT(DISTINCT b.""BookId"") AS ""UsageCount"",
                       COUNT(DISTINCT CASE WHEN b.""IsActive"" THEN b.""BookId"" END) AS ""SecondaryUsageCount""
                FROM ""Publishers"" p
                LEFT JOIN ""Books"" b ON b.""PublisherId"" = p.""PublisherId""
                WHERE (@Search = '' OR p.""PublisherName"" ILIKE @Pattern OR p.""Address"" ILIKE @Pattern OR p.""Phone"" ILIKE @Pattern OR p.""Email"" ILIKE @Pattern OR p.""Website"" ILIKE @Pattern OR CAST(p.""PublisherId"" AS text) = @Search)
                GROUP BY p.""PublisherId"", p.""PublisherName"", p.""Address"", p.""Phone"", p.""Email"", p.""Website"", p.""IsActive"", p.""CreatedAt""
                ORDER BY {orderBy};";
            using var connection = _dbHelper.GetConnection();
            var keyword = search?.Trim() ?? string.Empty;
            return await connection.QueryAsync<PublisherDTO>(sql, new { Search = keyword, Pattern = "%" + keyword + "%" });
        }

        public async Task<int> UsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT b.""BookId"")
                FROM ""Publishers"" p
                LEFT JOIN ""Books"" b ON b.""PublisherId"" = p.""PublisherId""
                WHERE p.""PublisherId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

        public async Task<int> SecondaryUsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT CASE WHEN b.""IsActive"" THEN b.""BookId"" END)
                FROM ""Publishers"" p
                LEFT JOIN ""Books"" b ON b.""PublisherId"" = p.""PublisherId""
                WHERE p.""PublisherId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

    }
}
