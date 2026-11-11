using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng LoanItems (Chi tiết từng cuốn sách trong phiếu mượn).
    /// </summary>
    public class LoanItem
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho chi tiết mượn.
        /// </summary>
        public int LoanItemId { get; set; }

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến LoanId của bảng Loans (Phiếu mượn chứa cuốn sách này).
        /// </summary>
        public int LoanId { get; set; }

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến BookCopyId của bảng BookCopies (Bản sao cuốn sách cụ thể được mượn).
        /// </summary>
        public int BookCopyId { get; set; }

        /// <summary>
        /// Hạn phải trả sách (Bắt buộc).
        /// </summary>
        public DateTime DueAt { get; set; }

        /// <summary>
        /// Thời điểm thực tế đã trả sách (Tùy chọn, null nếu sách chưa được trả).
        /// </summary>
        public DateTime? ReturnedAt { get; set; }

        /// <summary>
        /// Trạng thái chi tiết mượn ('Borrowed', 'Returned', 'Lost'). Mặc định: 'Borrowed'.
        /// </summary>
        public string ItemStatus { get; set; } = "Borrowed";

        /// <summary>
        /// Tình trạng cuốn sách tại thời điểm trả ('New', 'Good', 'Fair', 'Damaged' hoặc null nếu chưa trả).
        /// </summary>
        public string? ReturnCondition { get; set; }

        /// <summary>
        /// Ghi chú riêng cho chi tiết mượn này (Tùy chọn, tối đa 500 ký tự).
        /// </summary>
        public string? Notes { get; set; }
    }
}
