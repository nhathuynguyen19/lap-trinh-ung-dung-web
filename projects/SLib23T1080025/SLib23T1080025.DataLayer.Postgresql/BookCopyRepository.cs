using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Truy xuất Bản sao sách trên PostgreSQL bằng Dapper: LEFT JOIN vị trí,
    /// đầu sách và phiếu đang mượn; SQL có tham số, định danh nháy kép.
    /// </summary>
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly DbHelper _dbHelper;

        public BookCopyRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper
                ?? throw new System.Exception("DbHelper không được null.");
        }

        private const string SelectSql = @"
            SELECT bc.""BookCopyId"", bc.""BookId"", bc.""Barcode"", bc.""LocationId"",
                   bc.""AcquisitionDate"", bc.""AcquisitionPrice"", bc.""CopyCondition"",
                   bc.""CopyStatus"", bc.""Notes"",
                   l.""LocationName"" AS ""LocationName"", l.""LocationCode"" AS ""LocationCode"",
                   b.""Title"" AS ""BookTitle"",
                   (SELECT lo.""LoanCode"" FROM ""LoanItems"" li
                      JOIN ""Loans"" lo ON lo.""LoanId"" = li.""LoanId""
                     WHERE li.""BookCopyId"" = bc.""BookCopyId""
                       AND li.""ReturnedAt"" IS NULL AND li.""ItemStatus"" = 'Borrowed'
                     LIMIT 1) AS ""ActiveLoanCode"",
                   (SELECT COUNT(1) FROM ""LoanItems"" li
                     WHERE li.""BookCopyId"" = bc.""BookCopyId"") AS ""LoanHistoryCount""
            FROM ""BookCopies"" bc
            LEFT JOIN ""Locations"" l ON l.""LocationId"" = bc.""LocationId""
            LEFT JOIN ""Books"" b ON b.""BookId"" = bc.""BookId""";

        public async Task<IEnumerable<BookCopyDTO>> ListByBookAsync(int bookId)
        {
            var sql = SelectSql + @"
                WHERE bc.""BookId"" = @BookId
                ORDER BY bc.""Barcode"" ASC, bc.""BookCopyId"" ASC;";
            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<BookCopyDTO>(sql, new { BookId = bookId });
        }

        public async Task<BookCopyDTO?> GetAsync(int bookCopyId)
        {
            var sql = SelectSql + @" WHERE bc.""BookCopyId"" = @BookCopyId;";
            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<BookCopyDTO>(
                sql, new { BookCopyId = bookCopyId });
        }

        public async Task<int> AddAsync(int bookId, string barcode)
        {
            return await AddAsync(new BookCopy { BookId = bookId, Barcode = barcode });
        }

        public async Task<int> AddAsync(BookCopy data)
        {
            const string sql = @"
                INSERT INTO ""BookCopies""
                    (""BookId"", ""Barcode"", ""LocationId"", ""AcquisitionDate"", ""AcquisitionPrice"",
                     ""CopyCondition"", ""CopyStatus"", ""Notes"")
                VALUES
                    (@BookId, @Barcode, @LocationId, @AcquisitionDate, @AcquisitionPrice,
                     @CopyCondition, @CopyStatus, @Notes)
                RETURNING ""BookCopyId"";";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(BookCopy data)
        {
            const string sql = @"
                UPDATE ""BookCopies""
                SET ""Barcode"" = @Barcode,
                    ""LocationId"" = @LocationId,
                    ""AcquisitionDate"" = @AcquisitionDate,
                    ""AcquisitionPrice"" = @AcquisitionPrice,
                    ""CopyCondition"" = @CopyCondition,
                    ""CopyStatus"" = @CopyStatus,
                    ""Notes"" = @Notes
                WHERE ""BookCopyId"" = @BookCopyId;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> BarcodeExistsAsync(string barcode, int excludeBookCopyId)
        {
            const string sql = @"
                SELECT COUNT(1) FROM ""BookCopies""
                WHERE LOWER(""Barcode"") = LOWER(@Barcode)
                  AND ""BookCopyId"" <> @ExcludeBookCopyId;";
            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(
                sql, new { Barcode = barcode, ExcludeBookCopyId = excludeBookCopyId });
            return count > 0;
        }

        public async Task<bool> IsUsedAsync(int bookCopyId)
        {
            const string sql = @"
                SELECT COUNT(1) FROM ""LoanItems"" WHERE ""BookCopyId"" = @BookCopyId;";
            using var connection = _dbHelper.GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(
                sql, new { BookCopyId = bookCopyId });
            return count > 0;
        }

        public async Task<bool> DeleteAsync(int bookCopyId)
        {
            const string sql = @"DELETE FROM ""BookCopies"" WHERE ""BookCopyId"" = @BookCopyId;";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteAsync(sql, new { BookCopyId = bookCopyId }) > 0;
        }
    }
}
