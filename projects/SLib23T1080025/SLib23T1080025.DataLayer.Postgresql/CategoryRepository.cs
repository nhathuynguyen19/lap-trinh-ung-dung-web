using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu thực thể Thể loại (Categories) trên PostgreSQL sử dụng Dapper.
    /// </summary>
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DbHelper _dbHelper;

        public CategoryRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Category>> ListAsync()
        {
            const string sql = @"
                SELECT ""CategoryId"", ""CategoryName"", ""ParentCategoryId"", ""Description"", ""IsActive""
                FROM ""Categories""
                ORDER BY ""CategoryId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Category>(sql);
        }

        public async Task<Category?> GetAsync(int id)
        {
            const string sql = @"
                SELECT ""CategoryId"", ""CategoryName"", ""ParentCategoryId"", ""Description"", ""IsActive""
                FROM ""Categories""
                WHERE ""CategoryId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Category data)
        {
            const string sql = @"
                INSERT INTO ""Categories"" (""CategoryName"", ""ParentCategoryId"", ""Description"", ""IsActive"")
                VALUES (@CategoryName, @ParentCategoryId, @Description, @IsActive)
                RETURNING ""CategoryId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Category data)
        {
            const string sql = @"
                UPDATE ""Categories""
                SET ""CategoryName"" = @CategoryName,
                    ""ParentCategoryId"" = @ParentCategoryId,
                    ""Description"" = @Description,
                    ""IsActive"" = @IsActive
                WHERE ""CategoryId"" = @CategoryId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Categories""
                WHERE ""CategoryId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            const string sql = @"
                SELECT 
                    (SELECT COUNT(1) FROM ""Categories"" WHERE ""ParentCategoryId"" = @Id) +
                    (SELECT COUNT(1) FROM ""BookCategories"" WHERE ""CategoryId"" = @Id);";

            using var connection = _dbHelper.GetConnection();
            var totalCount = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return totalCount > 0;
        }
        public async Task<IEnumerable<CategoryDTO>> SearchAsync(string? search, string? sort)
        {
            var orderBy = sort switch
            {
                "usage" => "\"UsageCount\" DESC, c.\"CategoryName\" ASC",
                "status" => "c.\"IsActive\" DESC, c.\"CategoryName\" ASC",
                "newest" => "c.\"CategoryId\" DESC",
                "name-desc" => "c.\"CategoryName\" DESC",
                _ => "c.\"CategoryName\" ASC"
            };
            var sql = $@"
                SELECT c.""CategoryId"", c.""CategoryName"", c.""ParentCategoryId"", c.""Description"", c.""IsActive"", parent.""CategoryName"" AS ""ParentCategoryName"",
                       COUNT(DISTINCT bc.""BookId"") AS ""UsageCount"",
                       COUNT(DISTINCT child.""CategoryId"") AS ""SecondaryUsageCount""
                FROM ""Categories"" c
                LEFT JOIN ""Categories"" parent ON parent.""CategoryId"" = c.""ParentCategoryId"" LEFT JOIN ""BookCategories"" bc ON bc.""CategoryId"" = c.""CategoryId"" LEFT JOIN ""Categories"" child ON child.""ParentCategoryId"" = c.""CategoryId""
                WHERE (@Search = '' OR c.""CategoryName"" ILIKE @Pattern OR c.""Description"" ILIKE @Pattern OR parent.""CategoryName"" ILIKE @Pattern OR CAST(c.""CategoryId"" AS text) = @Search)
                GROUP BY c.""CategoryId"", c.""CategoryName"", c.""ParentCategoryId"", c.""Description"", c.""IsActive"", parent.""CategoryName""
                ORDER BY {orderBy};";
            using var connection = _dbHelper.GetConnection();
            var keyword = search?.Trim() ?? string.Empty;
            return await connection.QueryAsync<CategoryDTO>(sql, new { Search = keyword, Pattern = "%" + keyword + "%" });
        }

        public async Task<int> UsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT bc.""BookId"")
                FROM ""Categories"" c
                LEFT JOIN ""Categories"" parent ON parent.""CategoryId"" = c.""ParentCategoryId"" LEFT JOIN ""BookCategories"" bc ON bc.""CategoryId"" = c.""CategoryId"" LEFT JOIN ""Categories"" child ON child.""ParentCategoryId"" = c.""CategoryId""
                WHERE c.""CategoryId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

        public async Task<int> SecondaryUsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT child.""CategoryId"")
                FROM ""Categories"" c
                LEFT JOIN ""Categories"" parent ON parent.""CategoryId"" = c.""ParentCategoryId"" LEFT JOIN ""BookCategories"" bc ON bc.""CategoryId"" = c.""CategoryId"" LEFT JOIN ""Categories"" child ON child.""ParentCategoryId"" = c.""CategoryId""
                WHERE c.""CategoryId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

    }
}
