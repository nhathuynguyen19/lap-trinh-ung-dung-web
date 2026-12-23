using System.Linq;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>Đọc số liệu trang chủ trực tiếp từ PostgreSQL, không dùng số giả.</summary>
    public class HomeDashboardRepository : IHomeDashboardRepository
    {
        private readonly DbHelper _dbHelper;
        public HomeDashboardRepository(DbHelper dbHelper) => _dbHelper = dbHelper;

        public async Task<HomeDashboardDTO> GetDashboardAsync()
        {
            const string countsSql = @"
SELECT
 (SELECT COUNT(*)::int FROM ""Books"" WHERE ""IsActive"") AS ""BookCount"",
 (SELECT COUNT(*)::int FROM ""BookCopies"" WHERE ""CopyStatus""='Available') AS ""AvailableCopyCount"",
 (SELECT COUNT(*)::int FROM ""BookCopies"" WHERE ""CopyStatus""='OnLoan') AS ""OnLoanCopyCount"",
 (SELECT COUNT(*)::int FROM ""Members"" WHERE ""MemberStatus""='Active') AS ""MemberCount"",
 (SELECT COUNT(*)::int FROM ""Loans"" WHERE ""LoanStatus""='Active') AS ""ActiveLoanCount"",
 (SELECT COUNT(*)::int FROM ""LoanItems"" WHERE ""ReturnedAt"" IS NULL AND ""DueAt""::date=CURRENT_DATE) AS ""DueTodayCount"",
 (SELECT COUNT(*)::int FROM ""LoanItems"" WHERE ""ReturnedAt"" IS NULL AND ""DueAt""::date<CURRENT_DATE) AS ""OverdueCount"",
 (SELECT COUNT(*)::int FROM ""LoanItems"" WHERE ""ReturnedAt""::date=CURRENT_DATE) AS ""ReturnedTodayCount"",
 (SELECT COUNT(*)::int FROM ""Authors"" WHERE ""IsActive"") AS ""AuthorCount"",
 (SELECT COUNT(*)::int FROM ""Publishers"" WHERE ""IsActive"") AS ""PublisherCount"",
 (SELECT COUNT(*)::int FROM ""Categories"" WHERE ""IsActive"") AS ""CategoryCount"",
 (SELECT COUNT(*)::int FROM ""Languages"" WHERE ""IsActive"") AS ""LanguageCount"",
 (SELECT COUNT(*)::int FROM ""MemberTypes"" WHERE ""IsActive"") AS ""MemberTypeCount"",
 (SELECT COUNT(*)::int FROM ""Locations"" WHERE ""IsActive"") AS ""LocationCount"",
 (SELECT COUNT(*)::int FROM ""Employees"" WHERE ""IsWorking"") AS ""EmployeeCount"";";
            const string attentionSql = @"
SELECT l.""LoanCode"", m.""FullName"" AS ""MemberName"", b.""Title"" AS ""BookTitle"",
       bc.""Barcode"", li.""DueAt"",
       GREATEST(0, CURRENT_DATE - li.""DueAt""::date)::int AS ""OverdueDays""
FROM ""LoanItems"" li
JOIN ""Loans"" l ON l.""LoanId""=li.""LoanId""
JOIN ""Members"" m ON m.""MemberId""=l.""MemberId""
JOIN ""BookCopies"" bc ON bc.""BookCopyId""=li.""BookCopyId""
JOIN ""Books"" b ON b.""BookId""=bc.""BookId""
WHERE li.""ReturnedAt"" IS NULL AND li.""DueAt""::date<=CURRENT_DATE
ORDER BY li.""DueAt"", l.""LoanCode""
LIMIT 8;";
            using var connection = _dbHelper.GetConnection();
            var dashboard = await connection.QuerySingleAsync<HomeDashboardDTO>(countsSql);
            dashboard.AttentionItems = (await connection.QueryAsync<DashboardDueItemDTO>(attentionSql)).ToList();
            return dashboard;
        }
    }
}
