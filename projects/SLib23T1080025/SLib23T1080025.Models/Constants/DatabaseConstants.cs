namespace SLib23T1080025.Models.Constants
{
    /// <summary>
    /// Lớp tĩnh định nghĩa các hằng số dùng chung trong cơ sở dữ liệu LibraryManagementDB,
    /// tương ứng với các ràng buộc CHECK constraint và giá trị trạng thái chuẩn.
    /// Quy tắc đặt tên: TENBANG_TENCOT_GIATRI
    /// </summary>
    public static class DatabaseConstants
    {
        #region BookCopies - CopyCondition
        /// <summary>
        /// Tình trạng bản sao sách: Mới tinh / Hoàn hảo (New).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_NEW = "New";

        /// <summary>
        /// Tình trạng bản sao sách: Tốt, sử dụng bình thường (Good).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_GOOD = "Good";

        /// <summary>
        /// Tình trạng bản sao sách: Khá / Trung bình, có dấu hiệu hao mòn nhẹ (Fair).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_FAIR = "Fair";

        /// <summary>
        /// Tình trạng bản sao sách: Bị hư hỏng / rách nát (Damaged).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_DAMAGED = "Damaged";
        #endregion

        #region BookCopies - CopyStatus
        /// <summary>
        /// Trạng thái bản sao sách: Sẵn sàng trên kệ để mượn (Available).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_AVAILABLE = "Available";

        /// <summary>
        /// Trạng thái bản sao sách: Đang được độc giả mượn (OnLoan).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_ONLOAN = "OnLoan";

        /// <summary>
        /// Trạng thái bản sao sách: Đã được giữ trước / đặt chỗ (Reserved).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_RESERVED = "Reserved";

        /// <summary>
        /// Trạng thái bản sao sách: Bị thất lạc / mất (Lost).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_LOST = "Lost";

        /// <summary>
        /// Trạng thái bản sao sách: Đã rút khỏi lưu thông / thanh lý (Withdrawn).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_WITHDRAWN = "Withdrawn";
        #endregion

        #region Members - Gender
        /// <summary>
        /// Giới tính độc giả: Nam (Male).
        /// </summary>
        public const string MEMBERS_GENDER_MALE = "Male";

        /// <summary>
        /// Giới tính độc giả: Nữ (Female).
        /// </summary>
        public const string MEMBERS_GENDER_FEMALE = "Female";

        /// <summary>
        /// Giới tính độc giả: Khác (Other).
        /// </summary>
        public const string MEMBERS_GENDER_OTHER = "Other";
        #endregion

        #region Members - MemberStatus
        /// <summary>
        /// Trạng thái thẻ độc giả: Đang hoạt động bình thường (Active).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Trạng thái thẻ độc giả: Bị tạm đình chỉ / khóa thẻ (Suspended).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_SUSPENDED = "Suspended";

        /// <summary>
        /// Trạng thái thẻ độc giả: Đã hết hạn thẻ (Expired).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_EXPIRED = "Expired";

        /// <summary>
        /// Trạng thái thẻ độc giả: Đã đóng / hủy thẻ vĩnh viễn (Closed).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_CLOSED = "Closed";
        #endregion

        #region Loans - LoanStatus
        /// <summary>
        /// Trạng thái phiếu mượn: Đang có hiệu lực / đang mượn (Active).
        /// </summary>
        public const string LOANS_LOANSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Trạng thái phiếu mượn: Đã hoàn tất trả toàn bộ sách (Completed).
        /// </summary>
        public const string LOANS_LOANSTATUS_COMPLETED = "Completed";

        /// <summary>
        /// Trạng thái phiếu mượn: Đã hủy phiếu (Cancelled).
        /// </summary>
        public const string LOANS_LOANSTATUS_CANCELLED = "Cancelled";
        #endregion

        #region LoanItems - ItemStatus
        /// <summary>
        /// Trạng thái chi tiết mượn: Đang mượn, chưa trả (Borrowed).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_BORROWED = "Borrowed";

        /// <summary>
        /// Trạng thái chi tiết mượn: Đã hoàn trả vào kho (Returned).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_RETURNED = "Returned";

        /// <summary>
        /// Trạng thái chi tiết mượn: Báo mất sách (Lost).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_LOST = "Lost";
        #endregion

        #region LoanItems - ReturnCondition
        /// <summary>
        /// Tình trạng sách khi trả: Mới tinh / như ban đầu (New).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_NEW = "New";

        /// <summary>
        /// Tình trạng sách khi trả: Tốt (Good).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_GOOD = "Good";

        /// <summary>
        /// Tình trạng sách khi trả: Khá / Trung bình (Fair).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_FAIR = "Fair";

        /// <summary>
        /// Tình trạng sách khi trả: Bị hư hại / rách hỏng (Damaged).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_DAMAGED = "Damaged";
        #endregion
    }
}
