using System.ComponentModel.DataAnnotations;
using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Publishers (Nhà xuất bản).
    /// </summary>
    public class Publisher
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho nhà xuất bản.
        /// </summary>
        public int PublisherId { get; set; }

        /// <summary>
        /// Tên nhà xuất bản (Bắt buộc, tối đa 200 ký tự).
        /// </summary>
        [StringLength(200, ErrorMessage = "Tối đa 200 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string PublisherName { get; set; } = string.Empty;

        /// <summary>
        /// Địa chỉ trụ sở nhà xuất bản (Tùy chọn, tối đa 300 ký tự).
        /// </summary>
        [StringLength(300, ErrorMessage = "Tối đa 300 ký tự.")]
        public string? Address { get; set; }

        /// <summary>
        /// Số điện thoại liên hệ (Tùy chọn, tối đa 20 ký tự).
        /// </summary>
        [StringLength(20, ErrorMessage = "Tối đa 20 ký tự.")]
        public string? Phone { get; set; }

        /// <summary>
        /// Địa chỉ thư điện tử (Tùy chọn, tối đa 254 ký tự).
        /// </summary>
        [StringLength(254, ErrorMessage = "Tối đa 254 ký tự.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string? Email { get; set; }

        /// <summary>
        /// Địa chỉ website chính thức (Tùy chọn, tối đa 300 ký tự).
        /// </summary>
        [StringLength(300, ErrorMessage = "Tối đa 300 ký tự.")]
        [Url(ErrorMessage = "Website phải là URL hợp lệ.")]
        public string? Website { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (Mặc định: true - đang hoạt động).
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Thời điểm bản ghi được tạo trong hệ thống.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
