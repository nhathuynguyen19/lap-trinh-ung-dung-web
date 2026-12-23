using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu chỉ đọc cho thực thể Bản sao sách (BookCopies)
    /// trên PostgreSQL sử dụng Dapper, liên kết bảng Locations để hiển thị tên vị trí.
    /// </summary>
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly DbHelper _dbHelper;

        public BookCopyRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper
                ?? throw new System.Exception("DbHelper không được null.");
        }

        public async Task<IEnumerable<BookCopyDTO>> ListByBookAsync(int bookId)
        {
            const string sql = @"
                SELECT bc.""BookCopyId"", bc.""BookId"", bc.""Barcode"", bc.""LocationId"",
                       bc.""AcquisitionDate"", bc.""AcquisitionPrice"", bc.""CopyCondition"",
                       bc.""CopyStatus"", bc.""Notes"",
                       l.""LocationName"" AS ""LocationName""
                FROM ""BookCopies"" bc
                LEFT JOIN ""Locations"" l ON l.""LocationId"" = bc.""LocationId""
                WHERE bc.""BookId"" = @BookId
                ORDER BY bc.""BookCopyId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<BookCopyDTO>(sql, new { BookId = bookId });
        }
        public async Task<int> AddAsync(int bookId, string barcode)
        {
            const string sql = @"INSERT INTO ""BookCopies"" (""BookId"", ""Barcode"") VALUES (@BookId, @Barcode) RETURNING ""BookCopyId"";";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { BookId = bookId, Barcode = barcode });
        }
    }
}
