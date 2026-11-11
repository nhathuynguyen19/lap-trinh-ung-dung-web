using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Books (Đầu sách / Thông tin sách).
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho đầu sách.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Mã tiêu chuẩn quốc tế cho sách ISBN (Tùy chọn, duy nhất nếu có, tối đa 20 ký tự).
        /// </summary>
        public string? ISBN { get; set; }

        /// <summary>
        /// Nhan đề / Tựa đề chính của sách (Bắt buộc, tối đa 300 ký tự).
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Nhan đề phụ của sách (Tùy chọn, tối đa 300 ký tự).
        /// </summary>
        public string? Subtitle { get; set; }

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến PublisherId của bảng Publishers (Tùy chọn).
        /// </summary>
        public int? PublisherId { get; set; }

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến LanguageId của bảng Languages (Tùy chọn).
        /// </summary>
        public int? LanguageId { get; set; }

        /// <summary>
        /// Năm xuất bản (Tùy chọn, từ 1000 đến 9999).
        /// </summary>
        public short? PublicationYear { get; set; }

        /// <summary>
        /// Phiên bản / Lần tái bản (Tùy chọn, tối đa 50 ký tự).
        /// </summary>
        public string? Edition { get; set; }

        /// <summary>
        /// Tóm tắt nội dung / Giới thiệu sách (Tùy chọn).
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Tổng số trang của sách (Tùy chọn, phải > 0).
        /// </summary>
        public int? PageCount { get; set; }

        /// <summary>
        /// Đường dẫn lưu trữ ảnh bìa sách (Tùy chọn, tối đa 500 ký tự).
        /// </summary>
        public string? CoverImagePath { get; set; }

        /// <summary>
        /// Trạng thái hoạt động / hiển thị (Mặc định: true).
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Thời điểm tạo bản ghi.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời điểm cập nhật bản ghi gần nhất (Tùy chọn).
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
