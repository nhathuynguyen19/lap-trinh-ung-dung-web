using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu thực thể Tác giả (Authors) trên PostgreSQL sử dụng Dapper.
    /// </summary>
    public class AuthorRepository : IAuthorRepository
    {
        private readonly DbHelper _dbHelper;

        public AuthorRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Author>> ListAsync()
        {
            const string sql = @"
                SELECT ""AuthorId"", ""AuthorName"", ""Biography"", ""BirthDate"", ""DeathDate"", ""IsActive""
                FROM ""Authors""
                ORDER BY ""AuthorId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Author>(sql);
        }

        public async Task<Author?> GetAsync(int id)
        {
            const string sql = @"
                SELECT ""AuthorId"", ""AuthorName"", ""Biography"", ""BirthDate"", ""DeathDate"", ""IsActive""
                FROM ""Authors""
                WHERE ""AuthorId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Author>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Author data)
        {
            const string sql = @"
                INSERT INTO ""Authors"" (""AuthorName"", ""Biography"", ""BirthDate"", ""DeathDate"", ""IsActive"")
                VALUES (@AuthorName, @Biography, @BirthDate, @DeathDate, @IsActive)
                RETURNING ""AuthorId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Author data)
        {
            const string sql = @"
                UPDATE ""Authors""
                SET ""AuthorName"" = @AuthorName,
                    ""Biography"" = @Biography,
                    ""BirthDate"" = @BirthDate,
                    ""DeathDate"" = @DeathDate,
                    ""IsActive"" = @IsActive
                WHERE ""AuthorId"" = @AuthorId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Authors""
                WHERE ""AuthorId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM ""BookAuthors""
                WHERE ""AuthorId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
