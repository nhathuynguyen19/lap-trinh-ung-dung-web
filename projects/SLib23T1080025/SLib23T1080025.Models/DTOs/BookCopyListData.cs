using SLib23T1080025.Models.DTOs;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// Đổ dữ liệu màn hình danh sách bản sao của một đầu sách: mã/tiêu đề
    /// đầu sách kèm danh sách các bản sao thuộc đầu sách đó.
    /// Chỉ chứa dữ liệu hiển thị, không truy vấn DB hoặc phụ thuộc WebApp.
    /// </summary>
    public class BookCopyListData
    {
        /// <summary>
        /// Mã đầu sách (Books.BookId).
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Tiêu đề đầu sách dùng hiển thị tiêu đề màn hình.
        /// </summary>
        public string? BookTitle { get; set; }

        /// <summary>
        /// Danh sách bản sao thuộc đầu sách, kèm tên vị trí lưu trữ.
        /// </summary>
        public List<BookCopyDTO> Copies { get; set; } = new();
    }
}
