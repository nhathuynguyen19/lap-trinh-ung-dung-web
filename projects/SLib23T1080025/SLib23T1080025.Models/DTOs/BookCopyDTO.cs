using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// DTO đại diện cho một bản sao cuốn sách (BookCopy) dùng hiển thị,
    /// kế thừa thực thể BookCopy và bổ sung tên vị trí lưu trữ.
    /// </summary>
    public class BookCopyDTO : BookCopy
    {
        /// <summary>
        /// Tên vị trí lưu trữ, ánh xạ từ cột "LocationName" của bảng Locations
        /// qua LEFT JOIN; null khi bản sao chưa gán vị trí.
        /// </summary>
        public string? LocationName { get; set; }

        /// <summary>Mã vị trí lưu trữ, ví dụ KHO1-T2-K01.</summary>
        public string? LocationCode { get; set; }

        /// <summary>Tiêu đề đầu sách chứa bản sao này.</summary>
        public string? BookTitle { get; set; }

        /// <summary>Mã phiếu đang mượn bản sao này; null khi không có phiếu đang mở.</summary>
        public string? ActiveLoanCode { get; set; }

        /// <summary>Tổng số dòng lịch sử mượn của bản sao.</summary>
        public int LoanHistoryCount { get; set; }

        public bool IsOnLoan => ActiveLoanCode is not null;

        /// <summary>
        /// Ghép dữ liệu người dùng vừa nhập (khi form lỗi) với thông tin hiển thị
        /// của bản ghi hiện tại để render lại form sửa không mất dữ liệu.
        /// </summary>
        public static BookCopyDTO From(BookCopyDTO current, BookCopy edited) => new()
        {
            BookCopyId = current.BookCopyId,
            BookId = current.BookId,
            Barcode = edited.Barcode,
            LocationId = edited.LocationId,
            AcquisitionDate = edited.AcquisitionDate,
            AcquisitionPrice = edited.AcquisitionPrice,
            CopyCondition = edited.CopyCondition,
            CopyStatus = edited.CopyStatus,
            Notes = edited.Notes,
            LocationName = current.LocationName,
            LocationCode = current.LocationCode,
            BookTitle = current.BookTitle,
            ActiveLoanCode = current.ActiveLoanCode,
            LoanHistoryCount = current.LoanHistoryCount
        };
    }
}
