namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể liên kết giữa Sách và Tác giả (Bảng BookAuthors - quan hệ Nhiều - Nhiều).
    /// </summary>
    public class BookAuthor
    {
        /// <summary>
        /// Khóa chính hợp thành (PK) & Khóa ngoại (FK): Tham chiếu đến BookId của bảng Books.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Khóa chính hợp thành (PK) & Khóa ngoại (FK): Tham chiếu đến AuthorId của bảng Authors.
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Thứ tự xuất hiện / đóng góp của tác giả (Mặc định: 1, phải > 0).
        /// </summary>
        public short AuthorOrder { get; set; } = 1;

        /// <summary>
        /// Vai trò đóng góp (Ví dụ: 'Chủ biên', 'Đồng tác giả', 'Biên dịch',... tối đa 100 ký tự).
        /// </summary>
        public string? Contribution { get; set; }
    }
}
