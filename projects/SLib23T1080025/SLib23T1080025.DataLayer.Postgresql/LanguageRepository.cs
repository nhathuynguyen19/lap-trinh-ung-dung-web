using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu thực thể Ngôn ngữ (Languages) trên PostgreSQL sử dụng Dapper.
    /// </summary>
    public class LanguageRepository : ILanguageRepository
    {
        private readonly DbHelper _dbHelper;

        public LanguageRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Language>> ListAsync()
        {
            const string sql = @"
                SELECT ""LanguageId"", ""LanguageCode"", ""LanguageName"", ""IsActive""
                FROM ""Languages""
                ORDER BY ""LanguageId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Language>(sql);
        }

        public async Task<Language?> GetAsync(int id)
        {
            const string sql = @"
                SELECT ""LanguageId"", ""LanguageCode"", ""LanguageName"", ""IsActive""
                FROM ""Languages""
                WHERE ""LanguageId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Language>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Language data)
        {
            const string sql = @"
                INSERT INTO ""Languages"" (""LanguageCode"", ""LanguageName"", ""IsActive"")
                VALUES (@LanguageCode, @LanguageName, @IsActive)
                RETURNING ""LanguageId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Language data)
        {
            const string sql = @"
                UPDATE ""Languages""
                SET ""LanguageCode"" = @LanguageCode,
                    ""LanguageName"" = @LanguageName,
                    ""IsActive"" = @IsActive
                WHERE ""LanguageId"" = @LanguageId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Languages""
                WHERE ""LanguageId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM ""Books""
                WHERE ""LanguageId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
