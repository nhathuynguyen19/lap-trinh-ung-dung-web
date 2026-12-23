using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện hợp đồng thao tác dữ liệu cho thực thể Đầu sách (Books),
    /// gồm các thao tác cơ bản từ ICommonRepository và các thao tác riêng
    /// của quản lý sách: tìm kiếm/phân trang, chi tiết hiển thị, liên kết
    /// tác giả/phân loại và đếm bản sao.
    /// </summary>
    public interface IBookRepository : ICommonRepository<Book>
    {
        /// <summary>
        /// Tìm kiếm đầu sách theo phân loại, nhà xuất bản, ngôn ngữ, từ khóa
        /// (tiêu đề, phụ đề hoặc tên tác giả), có phân trang.
        /// </summary>
        Task<BookSearchResult> SearchAsync(int? categoryId, int? publisherId, int? languageId, string? keyword, int page, int pageSize);

        /// <summary>
        /// Lấy chi tiết một đầu sách để hiển thị (kèm tên NXB, ngôn ngữ,
        /// tác giả, phân loại, số bản sao); null nếu không tồn tại.
        /// </summary>
        Task<BookDTO?> GetDetailAsync(int id);

        /// <summary>
        /// Lấy các tác giả đã gán cho đầu sách, sắp theo AuthorOrder rồi AuthorId.
        /// </summary>
        Task<IEnumerable<Author>> ListAuthorsAsync(int bookId);

        /// <summary>
        /// Lấy các phân loại đã gán cho đầu sách, sắp theo tên phân loại.
        /// </summary>
        Task<IEnumerable<Category>> ListCategoriesAsync(int bookId);

        /// <summary>
        /// Gán một tác giả vào đầu sách (AuthorOrder = lớn nhất hiện có + 1).
        /// </summary>
        Task<bool> AddAuthorAsync(int bookId, int authorId);

        /// <summary>
        /// Gỡ một tác giả khỏi đầu sách.
        /// </summary>
        Task<bool> RemoveAuthorAsync(int bookId, int authorId);

        /// <summary>
        /// Gán một phân loại vào đầu sách.
        /// </summary>
        Task<bool> AddCategoryAsync(int bookId, int categoryId);

        /// <summary>
        /// Gỡ một phân loại khỏi đầu sách.
        /// </summary>
        Task<bool> RemoveCategoryAsync(int bookId, int categoryId);

        /// <summary>
        /// Đếm số bản sao (BookCopy) thuộc đầu sách.
        /// </summary>
        Task<int> CountCopiesAsync(int bookId);

        /// <summary>Kiểm tra ISBN (đã chuẩn hóa bỏ gạch nối/khoảng trắng) đã tồn tại ở đầu sách khác chưa.</summary>
        Task<bool> IsbnExistsAsync(string normalizedIsbn, int excludeBookId);
    }
}
