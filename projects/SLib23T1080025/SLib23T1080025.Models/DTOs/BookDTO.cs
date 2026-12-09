using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// DTO đại diện cho thông tin đầu sách đưa về giao diện, kế thừa thực thể Book
    /// và bổ sung tên nhà xuất bản, tên ngôn ngữ, danh sách tác giả/phân loại
    /// (gộp thành chuỗi, phân cách dấu phẩy) và số bản sao.
    /// Các cột bổ sung được ánh xạ từ truy vấn JOIN/subquery ở BookRepository.
    /// </summary>
    public class BookDTO : Book
    {
        /// <summary>
        /// Tên nhà xuất bản, ánh xạ từ cột PublisherName của bảng Publishers qua LEFT JOIN.
        /// </summary>
        public string? PublisherName { get; set; }

        /// <summary>
        /// Tên ngôn ngữ, ánh xạ từ cột LanguageName của bảng Languages qua LEFT JOIN.
        /// </summary>
        public string? LanguageName { get; set; }

        /// <summary>
        /// Tên các tác giả của đầu sách, gộp bằng STRING_AGG, phân cách dấu phẩy,
        /// sắp theo AuthorOrder rồi AuthorId.
        /// </summary>
        public string? Authors { get; set; }

        /// <summary>
        /// Tên các phân loại của đầu sách, gộp bằng STRING_AGG, phân cách dấu phẩy,
        /// sắp theo tên phân loại.
        /// </summary>
        public string? Categories { get; set; }

        /// <summary>
        /// Số bản sao (BookCopy) thuộc đầu sách, đếm từ bảng BookCopies.
        /// </summary>
        public int CopyCount { get; set; }
    }
}
