using System.ComponentModel.DataAnnotations;
using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Authors (Tác giả).
    /// </summary>
    public class Author
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho tác giả.
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Tên tác giả (Bắt buộc, tối đa 200 ký tự).
        /// </summary>
        [StringLength(200, ErrorMessage = "Tối đa 200 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// Tiểu sử vắn tắt của tác giả (Tùy chọn).
        /// </summary>
        public string? Biography { get; set; }

        /// <summary>
        /// Ngày tháng năm sinh của tác giả (Tùy chọn).
        /// </summary>
        public DateOnly? BirthDate { get; set; }

        /// <summary>
        /// Ngày tháng năm mất của tác giả (Tùy chọn, phải >= BirthDate nếu có cả 2).
        /// </summary>
        public DateOnly? DeathDate { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (Mặc định: true).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
