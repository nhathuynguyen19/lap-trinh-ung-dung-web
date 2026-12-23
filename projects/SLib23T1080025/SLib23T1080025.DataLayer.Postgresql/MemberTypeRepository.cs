using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu thực thể Loại độc giả (MemberTypes) trên PostgreSQL sử dụng Dapper.
    /// </summary>
    public class MemberTypeRepository : IMemberTypeRepository
    {
        private readonly DbHelper _dbHelper;

        public MemberTypeRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<MemberType>> ListAsync()
        {
            const string sql = @"
                SELECT ""MemberTypeId"", ""TypeName"", ""MaxActiveLoans"", ""LoanPeriodDays"", ""MaxRenewals"", ""IsActive""
                FROM ""MemberTypes""
                ORDER BY ""MemberTypeId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<MemberType>(sql);
        }

        public async Task<MemberType?> GetAsync(int id)
        {
            const string sql = @"
                SELECT ""MemberTypeId"", ""TypeName"", ""MaxActiveLoans"", ""LoanPeriodDays"", ""MaxRenewals"", ""IsActive""
                FROM ""MemberTypes""
                WHERE ""MemberTypeId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<MemberType>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(MemberType data)
        {
            const string sql = @"
                INSERT INTO ""MemberTypes"" (""TypeName"", ""MaxActiveLoans"", ""LoanPeriodDays"", ""MaxRenewals"", ""IsActive"")
                VALUES (@TypeName, @MaxActiveLoans, @LoanPeriodDays, @MaxRenewals, @IsActive)
                RETURNING ""MemberTypeId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(MemberType data)
        {
            const string sql = @"
                UPDATE ""MemberTypes""
                SET ""TypeName"" = @TypeName,
                    ""MaxActiveLoans"" = @MaxActiveLoans,
                    ""LoanPeriodDays"" = @LoanPeriodDays,
                    ""MaxRenewals"" = @MaxRenewals,
                    ""IsActive"" = @IsActive
                WHERE ""MemberTypeId"" = @MemberTypeId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""MemberTypes""
                WHERE ""MemberTypeId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM ""Members""
                WHERE ""MemberTypeId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
        public async Task<IEnumerable<MemberTypeDTO>> SearchAsync(string? search, string? sort)
        {
            var orderBy = sort switch
            {
                "usage" => "\"UsageCount\" DESC, mt.\"TypeName\" ASC",
                "status" => "mt.\"IsActive\" DESC, mt.\"TypeName\" ASC",
                "newest" => "mt.\"MemberTypeId\" DESC",
                "name-desc" => "mt.\"TypeName\" DESC",
                _ => "mt.\"TypeName\" ASC"
            };
            var sql = $@"
                SELECT mt.""MemberTypeId"", mt.""TypeName"", mt.""MaxActiveLoans"", mt.""LoanPeriodDays"", mt.""MaxRenewals"", mt.""IsActive"",
                       COUNT(DISTINCT m.""MemberId"") AS ""UsageCount"",
                       COUNT(DISTINCT CASE WHEN m.""MemberStatus"" = 'Active' THEN m.""MemberId"" END) AS ""SecondaryUsageCount""
                FROM ""MemberTypes"" mt
                LEFT JOIN ""Members"" m ON m.""MemberTypeId"" = mt.""MemberTypeId""
                WHERE (@Search = '' OR mt.""TypeName"" ILIKE @Pattern OR CAST(mt.""MemberTypeId"" AS text) = @Search)
                GROUP BY mt.""MemberTypeId"", mt.""TypeName"", mt.""MaxActiveLoans"", mt.""LoanPeriodDays"", mt.""MaxRenewals"", mt.""IsActive""
                ORDER BY {orderBy};";
            using var connection = _dbHelper.GetConnection();
            var keyword = search?.Trim() ?? string.Empty;
            return await connection.QueryAsync<MemberTypeDTO>(sql, new { Search = keyword, Pattern = "%" + keyword + "%" });
        }

        public async Task<int> UsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT m.""MemberId"")
                FROM ""MemberTypes"" mt
                LEFT JOIN ""Members"" m ON m.""MemberTypeId"" = mt.""MemberTypeId""
                WHERE mt.""MemberTypeId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

        public async Task<int> SecondaryUsageCountAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT CASE WHEN m.""MemberStatus"" = 'Active' THEN m.""MemberId"" END)
                FROM ""MemberTypes"" mt
                LEFT JOIN ""Members"" m ON m.""MemberTypeId"" = mt.""MemberTypeId""
                WHERE mt.""MemberTypeId"" = @Id;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
        }

    }
}
