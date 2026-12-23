using System.Linq;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu Thành viên (Members) trên PostgreSQL sử dụng Dapper.
    /// Sử dụng định danh được nháy kép chính xác và truy vấn có tham số (không nội suy giá trị thô).
    /// </summary>
    public class MemberRepository : IMemberRepository
    {
        private readonly DbHelper _dbHelper;

        public MemberRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        private const int DefaultPageSize = 20;
        private const int MaxPageSize = 100;

        private static string? EscapeLikeValue(string? value)
        {
            if (value == null)
            {
                return null;
            }

            return value
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
        }

        public async Task<MemberSearchResult> SearchAsync(string? name, int? memberTypeId, string? status, int page, int pageSize)
        {
            // Phòng vệ khi gọi trực tiếp repository (service cũng đã chuẩn hóa).
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = DefaultPageSize;
            if (pageSize > MaxPageSize) pageSize = MaxPageSize;

            var searchName = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            var escapedName = EscapeLikeValue(searchName);

            const string countSql = @"
                SELECT COUNT(1)
                FROM ""Members"" m
                LEFT JOIN ""MemberTypes"" mt ON m.""MemberTypeId"" = mt.""MemberTypeId""
                WHERE (@Name IS NULL OR m.""FullName"" ILIKE '%' || @EscapedName || '%' ESCAPE '\')
                  AND (@MemberTypeId IS NULL OR m.""MemberTypeId"" = @MemberTypeId)
                  AND (@Status IS NULL OR
                       (CASE WHEN m.""MemberStatus"" = 'Active' AND m.""ExpiredAt"" < CURRENT_DATE
                             THEN 'Expired' ELSE m.""MemberStatus"" END) = @Status);";

            const string rowsSql = @"
                SELECT m.""MemberId"", m.""MemberCode"", m.""MemberTypeId"", m.""FullName"", m.""DateOfBirth"",
                       m.""Gender"", m.""Email"", m.""Phone"", m.""Address"", m.""Organization"",
                       m.""RegisteredAt"", m.""ExpiredAt"",
                       CASE WHEN m.""MemberStatus"" = 'Active' AND m.""ExpiredAt"" < CURRENT_DATE
                            THEN 'Expired' ELSE m.""MemberStatus"" END AS ""MemberStatus"",
                       m.""Notes"", mt.""TypeName"" AS ""MemberTypeName"",
                       (SELECT COUNT(1) FROM ""Loans"" l JOIN ""LoanItems"" li ON li.""LoanId"" = l.""LoanId""
                         WHERE l.""MemberId"" = m.""MemberId"" AND li.""ReturnedAt"" IS NULL
                           AND li.""ItemStatus"" = 'Borrowed') AS ""ActiveLoanCount"",
                       (SELECT COUNT(1) FROM ""Loans"" l JOIN ""LoanItems"" li ON li.""LoanId"" = l.""LoanId""
                         WHERE l.""MemberId"" = m.""MemberId"" AND li.""ReturnedAt"" IS NULL
                           AND li.""ItemStatus"" = 'Borrowed' AND li.""DueAt""::date < CURRENT_DATE) AS ""OverdueLoanCount""
                FROM ""Members"" m
                LEFT JOIN ""MemberTypes"" mt ON m.""MemberTypeId"" = mt.""MemberTypeId""
                WHERE (@Name IS NULL OR m.""FullName"" ILIKE '%' || @EscapedName || '%' ESCAPE '\')
                  AND (@MemberTypeId IS NULL OR m.""MemberTypeId"" = @MemberTypeId)
                  AND (@Status IS NULL OR
                       (CASE WHEN m.""MemberStatus"" = 'Active' AND m.""ExpiredAt"" < CURRENT_DATE
                             THEN 'Expired' ELSE m.""MemberStatus"" END) = @Status)
                ORDER BY m.""FullName"", m.""MemberId""
                OFFSET @Offset LIMIT @PageSize;";

            using var connection = _dbHelper.GetConnection();
            var countParam = new { Name = searchName, MemberTypeId = memberTypeId, Status = status, EscapedName = escapedName };
            var totalCount = await connection.ExecuteScalarAsync<int>(countSql, countParam);

            var totalPages = totalCount == 0 ? 1 : (int)System.Math.Ceiling((double)totalCount / pageSize);
            page = System.Math.Min(page, totalPages);
            var offset = (page - 1) * pageSize;

            var param = new
            {
                Name = searchName,
                MemberTypeId = memberTypeId,
                Status = status,
                EscapedName = escapedName,
                Offset = offset,
                PageSize = pageSize
            };
            var items = (await connection.QueryAsync<MemberDTO>(rowsSql, param)).ToList();

            return new MemberSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<MemberDTO?> GetAsync(int id)
        {
            const string sql = @"
                SELECT m.""MemberId"", m.""MemberCode"", m.""MemberTypeId"", m.""FullName"", m.""DateOfBirth"",
                       m.""Gender"", m.""Email"", m.""Phone"", m.""Address"", m.""Organization"",
                       m.""RegisteredAt"", m.""ExpiredAt"",
                       CASE WHEN m.""MemberStatus"" = 'Active' AND m.""ExpiredAt"" < CURRENT_DATE
                            THEN 'Expired' ELSE m.""MemberStatus"" END AS ""MemberStatus"",
                       m.""Notes"", mt.""TypeName"" AS ""MemberTypeName""
                FROM ""Members"" m
                LEFT JOIN ""MemberTypes"" mt ON m.""MemberTypeId"" = mt.""MemberTypeId""
                WHERE m.""MemberId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<MemberDTO>(sql, new { Id = id });
        }

        public async Task<MemberDetailsDTO?> GetDetailsAsync(int id)
        {
            const string memberSql = @"
                SELECT m.""MemberId"", m.""MemberCode"", m.""MemberTypeId"", m.""FullName"", m.""DateOfBirth"",
                       m.""Gender"", m.""Email"", m.""Phone"", m.""Address"", m.""Organization"",
                       m.""RegisteredAt"", m.""ExpiredAt"",
                       CASE WHEN m.""MemberStatus"" = 'Active' AND m.""ExpiredAt"" < CURRENT_DATE
                            THEN 'Expired' ELSE m.""MemberStatus"" END AS ""MemberStatus"",
                       m.""Notes"", mt.""TypeName"" AS ""MemberTypeName"",
                       COALESCE(mt.""MaxActiveLoans"", 0) AS ""MaxActiveLoans"",
                       COALESCE(mt.""LoanPeriodDays"", 0) AS ""LoanPeriodDays""
                FROM ""Members"" m
                LEFT JOIN ""MemberTypes"" mt ON m.""MemberTypeId"" = mt.""MemberTypeId""
                WHERE m.""MemberId"" = @Id;";

            const string historySql = @"
                SELECT l.""LoanId"", l.""LoanCode"", l.""BorrowedAt"", l.""LoanStatus"",
                       li.""LoanItemId"", li.""BookCopyId"", bc.""Barcode"", b.""Title"",
                       li.""DueAt"", li.""ReturnedAt"", li.""ItemStatus"", li.""ReturnCondition""
                FROM ""Loans"" l
                JOIN ""LoanItems"" li ON li.""LoanId"" = l.""LoanId""
                JOIN ""BookCopies"" bc ON bc.""BookCopyId"" = li.""BookCopyId""
                JOIN ""Books"" b ON b.""BookId"" = bc.""BookId""
                WHERE l.""MemberId"" = @Id
                ORDER BY (li.""ReturnedAt"" IS NULL) DESC, li.""DueAt"" ASC, l.""BorrowedAt"" DESC, li.""LoanItemId"" DESC;";

            using var connection = _dbHelper.GetConnection();
            var row = await connection.QueryFirstOrDefaultAsync<MemberDetailsRow>(memberSql, new { Id = id });
            if (row is null)
            {
                return null;
            }

            var history = (await connection.QueryAsync<MemberLoanHistoryItemDTO>(
                historySql, new { Id = id })).ToList();

            return new MemberDetailsDTO
            {
                Member = row,
                MaxActiveLoans = row.MaxActiveLoans,
                LoanPeriodDays = row.LoanPeriodDays,
                History = history,
                CurrentLoans = history.Where(x => x.IsCurrent).ToList()
            };
        }

        private sealed class MemberDetailsRow : MemberDTO
        {
            public int MaxActiveLoans { get; set; }
            public int LoanPeriodDays { get; set; }
        }

        public async Task<int> AddAsync(Member data)
        {
            const string sql = @"
                INSERT INTO ""Members"" (""MemberCode"", ""MemberTypeId"", ""FullName"", ""DateOfBirth"", ""Gender"",
                                       ""Email"", ""Phone"", ""Address"", ""Organization"", ""Notes"")
                VALUES (@MemberCode, @MemberTypeId, @FullName, @DateOfBirth, @Gender, @Email, @Phone, @Address, @Organization, @Notes)
                RETURNING ""MemberId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateProfileAsync(Member data)
        {
            const string sql = @"
                UPDATE ""Members""
                SET ""MemberCode"" = @MemberCode,
                    ""MemberTypeId"" = @MemberTypeId,
                    ""FullName"" = @FullName,
                    ""DateOfBirth"" = @DateOfBirth,
                    ""Gender"" = @Gender,
                    ""Email"" = @Email,
                    ""Phone"" = @Phone,
                    ""Address"" = @Address,
                    ""Organization"" = @Organization,
                    ""Notes"" = @Notes
                WHERE ""MemberId"" = @MemberId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            const string sql = @"
                UPDATE ""Members""
                SET ""MemberStatus"" = @Status
                WHERE ""MemberId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, Status = status });
            return rowsAffected > 0;
        }

        public async Task<bool> UpdateExpiryAndStatusAsync(int id, DateOnly expiry, string status)
        {
            const string sql = @"
                UPDATE ""Members""
                SET ""ExpiredAt"" = @Expiry,
                    ""MemberStatus"" = @Status
                WHERE ""MemberId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, Expiry = expiry, Status = status });
            return rowsAffected > 0;
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM ""Loans""
                WHERE ""MemberId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Members""
                WHERE ""MemberId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }
    }
}
