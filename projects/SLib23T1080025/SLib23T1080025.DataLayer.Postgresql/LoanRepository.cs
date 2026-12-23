using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
namespace SLib23T1080025.DataLayer.Postgresql;

public class LoanRepository(DbHelper db) : ILoanRepository
{
    private const string MemberCardSql = @"
        SELECT m.""MemberId"", m.""MemberCode"", m.""FullName"", mt.""TypeName"" AS MemberTypeName,
               m.""MemberStatus"", m.""ExpiredAt"", mt.""MaxActiveLoans"", mt.""LoanPeriodDays"",
               COUNT(li.""LoanItemId"") FILTER (WHERE li.""ReturnedAt"" IS NULL)::int AS ActiveItemCount,
               COUNT(li.""LoanItemId"") FILTER (WHERE li.""ReturnedAt"" IS NULL AND li.""DueAt"" < LOCALTIMESTAMP)::int AS OverdueItemCount
        FROM ""Members"" m
        JOIN ""MemberTypes"" mt ON mt.""MemberTypeId"" = m.""MemberTypeId""
        LEFT JOIN ""Loans"" l ON l.""MemberId"" = m.""MemberId"" AND l.""LoanStatus"" = 'Active'
        LEFT JOIN ""LoanItems"" li ON li.""LoanId"" = l.""LoanId""
    ";

    public async Task<List<MemberLoanCardDTO>> SearchMembersAsync(string keyword)
    {
        using var c = db.GetConnection();
        var rows = await c.QueryAsync<MemberLoanCardDTO>(MemberCardSql + @"
            WHERE m.""MemberCode"" ILIKE @kw OR m.""FullName"" ILIKE @kw OR COALESCE(m.""Phone"",'') ILIKE @kw OR COALESCE(m.""Email"",'') ILIKE @kw
            GROUP BY m.""MemberId"", mt.""TypeName"", mt.""MaxActiveLoans"", mt.""LoanPeriodDays""
            ORDER BY m.""FullName"" LIMIT 20", new { kw = $"%{keyword}%" });
        return rows.ToList();
    }

    public async Task<MemberLoanCardDTO?> GetMemberCardAsync(int memberId)
    {
        using var c = db.GetConnection();
        return await c.QuerySingleOrDefaultAsync<MemberLoanCardDTO>(MemberCardSql + @"
            WHERE m.""MemberId"" = @memberId
            GROUP BY m.""MemberId"", mt.""TypeName"", mt.""MaxActiveLoans"", mt.""LoanPeriodDays""", new { memberId });
    }

    public async Task<CopyQueueItemDTO?> FindCopyByBarcodeAsync(string barcode)
    {
        using var c = db.GetConnection();
        return await c.QuerySingleOrDefaultAsync<CopyQueueItemDTO>(@"
            SELECT bc.""BookCopyId"", bc.""Barcode"", b.""Title"", bc.""CopyStatus"", bc.""CopyCondition"", loc.""LocationName""
            FROM ""BookCopies"" bc JOIN ""Books"" b ON b.""BookId"" = bc.""BookId""
            LEFT JOIN ""Locations"" loc ON loc.""LocationId"" = bc.""LocationId""
            WHERE bc.""Barcode"" = @barcode", new { barcode });
    }

    public async Task<BorrowResultDTO> CreateLoanAsync(int memberId, IReadOnlyList<string> barcodes, string? notes)
    {
        using var c = db.GetConnection(); c.Open();
        using var tx = c.BeginTransaction();
        try
        {
            var card = await c.QuerySingleOrDefaultAsync<MemberLoanCardDTO>(MemberCardSql + @"
                WHERE m.""MemberId"" = @memberId
                GROUP BY m.""MemberId"", mt.""TypeName"", mt.""MaxActiveLoans"", mt.""LoanPeriodDays""",
                new { memberId }, tx) ?? throw new InvalidOperationException("Không tìm thấy độc giả.");
            if (card.BlockedReason != null) throw new InvalidOperationException(card.BlockedReason);
            if (barcodes.Count > card.RemainingQuota)
                throw new InvalidOperationException($"Chỉ còn mượn được {card.RemainingQuota} cuốn, hàng đợi có {barcodes.Count} cuốn.");

            var copies = new List<CopyQueueItemDTO>();
            foreach (var barcode in barcodes)
            {
                var copy = await c.QuerySingleOrDefaultAsync<CopyQueueItemDTO>(@"
                    SELECT bc.""BookCopyId"", bc.""Barcode"", b.""Title"", bc.""CopyStatus"", bc.""CopyCondition""
                    FROM ""BookCopies"" bc JOIN ""Books"" b ON b.""BookId"" = bc.""BookId""
                    WHERE bc.""Barcode"" = @barcode FOR UPDATE OF bc", new { barcode }, tx)
                    ?? throw new InvalidOperationException($"Không tìm thấy bản sao mã vạch {barcode}.");
                if (!copy.IsReady) throw new InvalidOperationException($"Bản sao {barcode} ({copy.Title}) không sẵn sàng: {copy.CopyStatus}.");
                copies.Add(copy);
            }

            var loanCode = "PM" + DateTime.Now.ToString("yyyyMMddHHmmss");
            var borrowedAt = DateTime.Now;
            var dueAt = borrowedAt.Date.AddDays(card.LoanPeriodDays).AddHours(23).AddMinutes(59);
            var loanId = await c.ExecuteScalarAsync<int>(@"
                INSERT INTO ""Loans"" (""LoanCode"", ""MemberId"", ""BorrowedAt"", ""LoanStatus"", ""Notes"")
                VALUES (@loanCode, @memberId, @borrowedAt, 'Active', @notes) RETURNING ""LoanId""",
                new { loanCode, memberId, borrowedAt, notes }, tx);
            foreach (var copy in copies)
            {
                await c.ExecuteAsync(@"INSERT INTO ""LoanItems"" (""LoanId"", ""BookCopyId"", ""DueAt"", ""ItemStatus"")
                    VALUES (@loanId, @copyId, @dueAt, 'Borrowed')", new { loanId, copyId = copy.BookCopyId, dueAt }, tx);
                await c.ExecuteAsync(@"UPDATE ""BookCopies"" SET ""CopyStatus"" = 'OnLoan' WHERE ""BookCopyId"" = @copyId",
                    new { copyId = copy.BookCopyId }, tx);
            }
            tx.Commit();
            return new BorrowResultDTO { LoanCode = loanCode, MemberName = card.FullName, BorrowedAt = borrowedAt, DueAt = dueAt, ItemCount = copies.Count };
        }
        catch { tx.Rollback(); throw; }
    }

    public async Task<List<ActiveLoanDTO>> FindActiveLoansAsync(string keyword)
    {
        using var c = db.GetConnection();
        var loans = (await c.QueryAsync<ActiveLoanDTO>(@"
            SELECT DISTINCT l.""LoanId"", l.""LoanCode"", m.""MemberCode"", m.""FullName"" AS MemberName, l.""BorrowedAt""
            FROM ""Loans"" l JOIN ""Members"" m ON m.""MemberId"" = l.""MemberId""
            JOIN ""LoanItems"" li ON li.""LoanId"" = l.""LoanId"" AND li.""ReturnedAt"" IS NULL
            JOIN ""BookCopies"" bc ON bc.""BookCopyId"" = li.""BookCopyId""
            WHERE l.""LoanStatus"" = 'Active' AND (l.""LoanCode"" ILIKE @kw OR bc.""Barcode"" ILIKE @kw
                   OR m.""MemberCode"" ILIKE @kw OR m.""FullName"" ILIKE @kw)
            ORDER BY l.""BorrowedAt"" DESC LIMIT 20", new { kw = $"%{keyword}%" })).ToList();
        foreach (var loan in loans) loan.Items = await LoadItemsAsync(c, loan.LoanId);
        return loans;
    }

    public Task<List<ActiveLoanDTO>> ListRecentLoansAsync(int take = 10) => FindActiveLoansAsync("");

    private static async Task<List<ReturnItemDTO>> LoadItemsAsync(System.Data.IDbConnection c, int loanId)
        => (await c.QueryAsync<ReturnItemDTO>(@"
            SELECT li.""LoanItemId"", bc.""Barcode"", b.""Title"", li.""DueAt""
            FROM ""LoanItems"" li JOIN ""BookCopies"" bc ON bc.""BookCopyId"" = li.""BookCopyId""
            JOIN ""Books"" b ON b.""BookId"" = bc.""BookId""
            WHERE li.""LoanId"" = @loanId AND li.""ReturnedAt"" IS NULL ORDER BY li.""DueAt""", new { loanId })).ToList();

    public async Task<ReturnResultDTO> CompleteReturnAsync(int loanId, IReadOnlyList<int> loanItemIds, string? condition)
    {
        using var c = db.GetConnection(); c.Open();
        using var tx = c.BeginTransaction();
        try
        {
            var loanCode = await c.ExecuteScalarAsync<string?>(
                @"SELECT ""LoanCode"" FROM ""Loans"" WHERE ""LoanId"" = @loanId AND ""LoanStatus"" = 'Active' FOR UPDATE",
                new { loanId }, tx) ?? throw new InvalidOperationException("Không tìm thấy phiếu mượn đang hoạt động.");
            var items = (await c.QueryAsync<ReturnItemDTO>(@"
                SELECT li.""LoanItemId"", bc.""Barcode"", b.""Title"", li.""DueAt""
                FROM ""LoanItems"" li JOIN ""BookCopies"" bc ON bc.""BookCopyId"" = li.""BookCopyId""
                JOIN ""Books"" b ON b.""BookId"" = bc.""BookId""
                WHERE li.""LoanId"" = @loanId AND li.""ReturnedAt"" IS NULL AND li.""LoanItemId"" = ANY(@ids) FOR UPDATE OF li",
                new { loanId, ids = loanItemIds.ToArray() }, tx)).ToList();
            if (items.Count == 0) throw new InvalidOperationException("Chưa chọn cuốn nào để trả, hoặc các cuốn đã được trả trước đó.");
            var fine = items.Sum(i => i.Fine);
            foreach (var item in items)
            {
                await c.ExecuteAsync(@"UPDATE ""LoanItems"" SET ""ItemStatus"" = 'Returned', ""ReturnedAt"" = LOCALTIMESTAMP,
                    ""ReturnCondition"" = @condition WHERE ""LoanItemId"" = @id", new { id = item.LoanItemId, condition }, tx);
                await c.ExecuteAsync(@"UPDATE ""BookCopies"" SET ""CopyStatus"" = 'Available', ""CopyCondition"" = COALESCE(@condition, ""CopyCondition"")
                    WHERE ""BookCopyId"" IN (SELECT ""BookCopyId"" FROM ""LoanItems"" WHERE ""LoanItemId"" = @id)",
                    new { id = item.LoanItemId, condition }, tx);
            }
            var remaining = await c.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)::int FROM ""LoanItems"" WHERE ""LoanId"" = @loanId AND ""ReturnedAt"" IS NULL", new { loanId }, tx);
            var completed = remaining == 0;
            if (completed)
                await c.ExecuteAsync(@"UPDATE ""Loans"" SET ""LoanStatus"" = 'Completed' WHERE ""LoanId"" = @loanId", new { loanId }, tx);
            tx.Commit();
            return new ReturnResultDTO { LoanCode = loanCode, ReturnedCount = items.Count, RemainingCount = remaining, TotalFine = fine, LoanCompleted = completed };
        }
        catch { tx.Rollback(); throw; }
    }

    public async Task<DashboardStatsDTO> GetDashboardStatsAsync()
    {
        using var c = db.GetConnection();
        return await c.QuerySingleAsync<DashboardStatsDTO>("""
SELECT (SELECT COUNT(*)::int FROM "Books" WHERE "IsActive") AS "TotalBooks",
(SELECT COUNT(*)::int FROM "BookCopies" WHERE "CopyStatus"='Available') AS "AvailableCopies",
(SELECT COUNT(*)::int FROM "Members" WHERE "MemberStatus"='Active') AS "TotalMembers",
(SELECT COUNT(*)::int FROM "Loans" WHERE "LoanStatus"='Active') AS "ActiveLoans",
(SELECT COUNT(*)::int FROM "LoanItems" WHERE "ReturnedAt" IS NULL AND "DueAt"<LOCALTIMESTAMP) AS "OverdueItems",
(SELECT COUNT(*)::int FROM "LoanItems" WHERE "ReturnedAt" IS NULL AND "DueAt"::date=CURRENT_DATE) AS "DueTodayItems",
(SELECT COUNT(*)::int FROM "LoanItems" WHERE "ReturnedAt"::date=CURRENT_DATE) AS "ReturnedTodayItems",
(SELECT COUNT(*)::int FROM "Employees" WHERE "IsWorking") AS "WorkingEmployees"
""");
    }
}
