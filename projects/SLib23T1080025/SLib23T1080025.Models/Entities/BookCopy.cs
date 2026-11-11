using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng BookCopies (Bản sao cuốn sách cụ thể có mã vạch riêng).
    /// </summary>
    public class BookCopy
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho bản sao cuốn sách.
        /// </summary>
        public int BookCopyId { get; set; }

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến BookId của bảng Books.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Mã vạch dán trên cuốn sách (Bắt buộc, duy nhất, tối đa 50 ký tự).
        /// </summary>
        public string Barcode { get; set; } = string.Empty;

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến LocationId của bảng Locations (Tùy chọn).
        /// </summary>
        public int? LocationId { get; set; }

        /// <summary>
        /// Ngày nhập cuốn sách về thư viện (Tùy chọn).
        /// </summary>
        public DateOnly? AcquisitionDate { get; set; }

        /// <summary>
        /// Đơn giá mua / giá trị định giá của cuốn sách (Tùy chọn, phải >= 0).
        /// </summary>
        public decimal? AcquisitionPrice { get; set; }

        /// <summary>
        /// Tình trạng vật lý của cuốn sách ('New', 'Good', 'Fair', 'Damaged'). Mặc định: 'Good'.
        /// </summary>
        public string CopyCondition { get; set; } = "Good";

        /// <summary>
        /// Trạng thái lưu thông của cuốn sách ('Available', 'OnLoan', 'Reserved', 'Lost', 'Withdrawn'). Mặc định: 'Available'.
        /// </summary>
        public string CopyStatus { get; set; } = "Available";

        /// <summary>
        /// Ghi chú riêng cho bản sao cuốn sách (Tùy chọn, tối đa 500 ký tự).
        /// </summary>
        public string? Notes { get; set; }
    }
}
