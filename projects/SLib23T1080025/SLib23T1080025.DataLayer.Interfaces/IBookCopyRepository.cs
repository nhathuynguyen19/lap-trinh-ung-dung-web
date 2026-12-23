using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1080025.Models.DTOs;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện hợp đồng truy xuất dữ liệu chỉ đọc cho thực thể Bản sao sách (BookCopies).
    /// Chỉ cung cấp truy vấn danh sách bản sao theo đầu sách, không có thao tác ghi dữ liệu.
    /// </summary>
    public interface IBookCopyRepository
    {
        /// <summary>
        /// Lấy toàn bộ bản sao thuộc một đầu sách, kèm tên vị trí lưu trữ.
        /// </summary>
        /// <param name="bookId">Mã đầu sách (Books.BookId).</param>
        /// <returns>Tập hợp bản sao; rỗng nếu đầu sách không có bản sao.</returns>
        Task<IEnumerable<BookCopyDTO>> ListByBookAsync(int bookId);
        Task<int> AddAsync(int bookId, string barcode);
    }
}
