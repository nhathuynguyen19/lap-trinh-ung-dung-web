using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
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
    }
}
