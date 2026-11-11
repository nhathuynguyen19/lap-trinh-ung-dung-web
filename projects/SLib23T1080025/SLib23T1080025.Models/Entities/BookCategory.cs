namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể liên kết giữa Sách và Thể loại (Bảng BookCategories - quan hệ Nhiều - Nhiều).
    /// </summary>
    public class BookCategory
    {
        /// <summary>
        /// Khóa chính hợp thành (PK) & Khóa ngoại (FK): Tham chiếu đến BookId của bảng Books.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Khóa chính hợp thành (PK) & Khóa ngoại (FK): Tham chiếu đến CategoryId của bảng Categories.
        /// </summary>
        public int CategoryId { get; set; }
    }
}
