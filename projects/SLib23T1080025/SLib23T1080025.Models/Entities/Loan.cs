using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Loans (Phiếu mượn sách).
    /// </summary>
    public class Loan
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho phiếu mượn.
        /// </summary>
        public int LoanId { get; set; }

        /// <summary>
        /// Mã phiếu mượn (Bắt buộc, duy nhất, tối đa 30 ký tự, ví dụ: 'PM20261014001').
        /// </summary>
        public string LoanCode { get; set; } = string.Empty;

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến MemberId của bảng Members (Độc giả mượn).
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến EmployeeId của bảng Employees (Nhân viên phụ trách lập phiếu, tùy chọn).
        /// </summary>
        public int? EmployeeId { get; set; }

        /// <summary>
        /// Thời điểm tạo phiếu / bắt đầu mượn sách.
        /// </summary>
        public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Trạng thái phiếu mượn ('Active', 'Completed', 'Cancelled'). Mặc định: 'Active'.
        /// </summary>
        public string LoanStatus { get; set; } = "Active";

        /// <summary>
        /// Ghi chú về phiếu mượn (Tùy chọn, tối đa 500 ký tự).
        /// </summary>
        public string? Notes { get; set; }
    }
}
