using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Postgresql
{
    /// <summary>
    /// Triển khai truy xuất dữ liệu thực thể Đầu sách (Books) trên PostgreSQL sử dụng Dapper.
    /// </summary>
    public class BookRepository : IBookRepository
    {
        private readonly DbHelper _dbHelper;

        public BookRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        private const string BookColumns = @"
                ""BookId"", ""ISBN"", ""Title"", ""Subtitle"", ""PublisherId"", ""LanguageId"",
                ""PublicationYear"", ""Edition"", ""Description"", ""PageCount"",
                ""CoverImagePath"", ""IsActive"", ""CreatedAt"", ""UpdatedAt""";

        /// <summary>
        /// Các cột hiển thị của BookDTO: trường Book + tên NXB/ngôn ngữ (LEFT JOIN),
        /// tác giả/phân loại gộp chuỗi (STRING_AGG) và số bản sao (COUNT).
        /// </summary>
        private const string DetailColumns = @"
                b.""BookId"", b.""ISBN"", b.""Title"", b.""Subtitle"", b.""PublisherId"", b.""LanguageId"",
                b.""PublicationYear"", b.""Edition"", b.""Description"", b.""PageCount"",
                b.""CoverImagePath"", b.""IsActive"", b.""CreatedAt"", b.""UpdatedAt"",
                p.""PublisherName"" AS ""PublisherName"",
                l.""LanguageName"" AS ""LanguageName"",
                (SELECT STRING_AGG(a.""AuthorName"", ', ' ORDER BY ba.""AuthorOrder"", ba.""AuthorId"")
                 FROM ""BookAuthors"" ba
                 JOIN ""Authors"" a ON a.""AuthorId"" = ba.""AuthorId""
                 WHERE ba.""BookId"" = b.""BookId"") AS ""Authors"",
                (SELECT STRING_AGG(c.""CategoryName"", ', ' ORDER BY c.""CategoryName"")
                 FROM ""BookCategories"" bc
                 JOIN ""Categories"" c ON c.""CategoryId"" = bc.""CategoryId""
                 WHERE bc.""BookId"" = b.""BookId"") AS ""Categories"",
                (SELECT COUNT(1)::int FROM ""BookCopies"" WHERE ""BookId"" = b.""BookId"") AS ""CopyCount""";

        private const string DetailFrom = @"
                FROM ""Books"" b
                LEFT JOIN ""Publishers"" p ON p.""PublisherId"" = b.""PublisherId""
                LEFT JOIN ""Languages"" l ON l.""LanguageId"" = b.""LanguageId""";

        public async Task<IEnumerable<Book>> ListAsync()
        {
            const string sql = @"
                SELECT " + BookColumns + @"
                FROM ""Books""
                ORDER BY ""BookId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Book>(sql);
        }

        public async Task<Book?> GetAsync(int id)
        {
            const string sql = @"
                SELECT " + BookColumns + @"
                FROM ""Books""
                WHERE ""BookId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { Id = id });
        }

        public async Task<BookDTO?> GetDetailAsync(int id)
        {
            const string sql = @"
                SELECT " + DetailColumns + DetailFrom + @"
                WHERE b.""BookId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<BookDTO>(sql, new { Id = id });
        }

        public async Task<BookSearchResult> SearchAsync(int? categoryId, int? publisherId, int? languageId, string? keyword, int page, int pageSize)
        {
            if (page < 1)
                page = 1;
            if (pageSize <= 0)
                pageSize = 10;

            var where = new StringBuilder();
            var parameters = new DynamicParameters();

            if (categoryId.HasValue)
            {
                where.Append(@" AND EXISTS (SELECT 1 FROM ""BookCategories"" bc WHERE bc.""BookId"" = b.""BookId"" AND bc.""CategoryId"" = @CategoryId)");
                parameters.Add("CategoryId", categoryId.Value);
            }

            if (publisherId.HasValue)
            {
                where.Append(@" AND b.""PublisherId"" = @PublisherId");
                parameters.Add("PublisherId", publisherId.Value);
            }

            if (languageId.HasValue)
            {
                where.Append(@" AND b.""LanguageId"" = @LanguageId");
                parameters.Add("LanguageId", languageId.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                where.Append(@"
                    AND (b.""Title"" ILIKE @Keyword
                         OR b.""Subtitle"" ILIKE @Keyword
                         OR EXISTS (SELECT 1
                                    FROM ""BookAuthors"" ba
                                    JOIN ""Authors"" a ON a.""AuthorId"" = ba.""AuthorId""
                                    WHERE ba.""BookId"" = b.""BookId""
                                      AND a.""AuthorName"" ILIKE @Keyword))");
                parameters.Add("Keyword", "%" + keyword.Trim() + "%");
            }

            string countSql = "SELECT COUNT(1)" + DetailFrom + " WHERE 1 = 1" + where;
            string itemsSql = @"
                SELECT " + DetailColumns + DetailFrom + @"
                WHERE 1 = 1" + where + @"
                ORDER BY b.""BookId"" ASC
                LIMIT @PageSize OFFSET @Offset;";

            parameters.Add("PageSize", pageSize);
            parameters.Add("Offset", (page - 1) * pageSize);

            using var connection = _dbHelper.GetConnection();
            int totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
            var items = await connection.QueryAsync<BookDTO>(itemsSql, parameters);

            return new BookSearchResult
            {
                Items = new List<BookDTO>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<int> AddAsync(Book data)
        {
            const string sql = @"
                INSERT INTO ""Books"" (""ISBN"", ""Title"", ""Subtitle"", ""PublisherId"", ""LanguageId"",
                    ""PublicationYear"", ""Edition"", ""Description"", ""PageCount"",
                    ""CoverImagePath"", ""IsActive"", ""CreatedAt"", ""UpdatedAt"")
                VALUES (@ISBN, @Title, @Subtitle, @PublisherId, @LanguageId,
                    @PublicationYear, @Edition, @Description, @PageCount,
                    @CoverImagePath, @IsActive, @CreatedAt, @UpdatedAt)
                RETURNING ""BookId"";";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Book data)
        {
            const string sql = @"
                UPDATE ""Books""
                SET ""ISBN"" = @ISBN,
                    ""Title"" = @Title,
                    ""Subtitle"" = @Subtitle,
                    ""PublisherId"" = @PublisherId,
                    ""LanguageId"" = @LanguageId,
                    ""PublicationYear"" = @PublicationYear,
                    ""Edition"" = @Edition,
                    ""Description"" = @Description,
                    ""PageCount"" = @PageCount,
                    ""CoverImagePath"" = @CoverImagePath,
                    ""IsActive"" = @IsActive,
                    ""UpdatedAt"" = @UpdatedAt
                WHERE ""BookId"" = @BookId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                DELETE FROM ""Books""
                WHERE ""BookId"" = @Id;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            var count = await CountCopiesAsync(id);
            return count > 0;
        }

        public async Task<IEnumerable<Author>> ListAuthorsAsync(int bookId)
        {
            const string sql = @"
                SELECT a.""AuthorId"", a.""AuthorName"", a.""Biography"", a.""BirthDate"", a.""DeathDate"", a.""IsActive""
                FROM ""BookAuthors"" ba
                JOIN ""Authors"" a ON a.""AuthorId"" = ba.""AuthorId""
                WHERE ba.""BookId"" = @BookId
                ORDER BY ba.""AuthorOrder"" ASC, a.""AuthorId"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Author>(sql, new { BookId = bookId });
        }

        public async Task<IEnumerable<Category>> ListCategoriesAsync(int bookId)
        {
            const string sql = @"
                SELECT c.""CategoryId"", c.""CategoryName"", c.""ParentCategoryId"", c.""Description"", c.""IsActive""
                FROM ""BookCategories"" bc
                JOIN ""Categories"" c ON c.""CategoryId"" = bc.""CategoryId""
                WHERE bc.""BookId"" = @BookId
                ORDER BY c.""CategoryName"" ASC;";

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryAsync<Category>(sql, new { BookId = bookId });
        }

        public async Task<bool> AddAuthorAsync(int bookId, int authorId)
        {
            const string sql = @"
                INSERT INTO ""BookAuthors"" (""BookId"", ""AuthorId"", ""AuthorOrder"", ""Contribution"")
                VALUES (@BookId, @AuthorId,
                    (SELECT COALESCE(MAX(""AuthorOrder""), 0) + 1
                     FROM ""BookAuthors"" WHERE ""BookId"" = @BookId),
                    NULL);";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { BookId = bookId, AuthorId = authorId });
            return rowsAffected > 0;
        }

        public async Task<bool> RemoveAuthorAsync(int bookId, int authorId)
        {
            const string sql = @"
                DELETE FROM ""BookAuthors""
                WHERE ""BookId"" = @BookId AND ""AuthorId"" = @AuthorId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { BookId = bookId, AuthorId = authorId });
            return rowsAffected > 0;
        }

        public async Task<bool> AddCategoryAsync(int bookId, int categoryId)
        {
            const string sql = @"
                INSERT INTO ""BookCategories"" (""BookId"", ""CategoryId"")
                VALUES (@BookId, @CategoryId);";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { BookId = bookId, CategoryId = categoryId });
            return rowsAffected > 0;
        }

        public async Task<bool> RemoveCategoryAsync(int bookId, int categoryId)
        {
            const string sql = @"
                DELETE FROM ""BookCategories""
                WHERE ""BookId"" = @BookId AND ""CategoryId"" = @CategoryId;";

            using var connection = _dbHelper.GetConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new { BookId = bookId, CategoryId = categoryId });
            return rowsAffected > 0;
        }

        public async Task<int> CountCopiesAsync(int bookId)
        {
            const string sql = @"
                SELECT COUNT(1)::int
                FROM ""BookCopies""
                WHERE ""BookId"" = @BookId;";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { BookId = bookId });
        }

        public async Task<bool> IsbnExistsAsync(string normalizedIsbn, int excludeBookId)
        {
            const string sql = @"
                SELECT EXISTS(
                    SELECT 1 FROM ""Books""
                    WHERE ""ISBN"" IS NOT NULL
                      AND UPPER(REPLACE(REPLACE(""ISBN"", '-', ''), ' ', '')) = @Isbn
                      AND ""BookId"" <> @ExcludeBookId);";
            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<bool>(sql, new { Isbn = normalizedIsbn, ExcludeBookId = excludeBookId });
        }
    }
}
