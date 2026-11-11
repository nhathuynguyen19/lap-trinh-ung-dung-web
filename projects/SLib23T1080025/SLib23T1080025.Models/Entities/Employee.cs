using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Employees (Nhân viên thư viện).
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho nhân viên.
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Tên của nhân viên (Bắt buộc, tối đa 50 ký tự).
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Họ và tên đệm của nhân viên (Bắt buộc, tối đa 100 ký tự).
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Ngày sinh của nhân viên (Tùy chọn).
        /// </summary>
        public DateOnly? DateOfBirth { get; set; }

        /// <summary>
        /// Email liên hệ / tài khoản đăng nhập (Bắt buộc, tối đa 50 ký tự).
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Số điện thoại liên lạc (Tùy chọn, tối đa 50 ký tự).
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Địa chỉ cư trú (Tùy chọn, tối đa 255 ký tự).
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Mật khẩu đăng nhập (Tùy chọn, tối đa 50 ký tự).
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Trạng thái làm việc (Bắt buộc: true - đang làm việc, false - đã nghỉ việc).
        /// </summary>
        public bool IsWorking { get; set; }
    }
}
