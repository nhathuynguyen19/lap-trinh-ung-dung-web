using System.ComponentModel.DataAnnotations;
namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Locations (Vị trí lưu trữ sách trong kho/thư viện).
    /// </summary>
    public class Location
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho vị trí lưu trữ.
        /// </summary>
        public int LocationId { get; set; }

        /// <summary>
        /// Mã định danh vị trí (Bắt buộc, duy nhất, tối đa 30 ký tự, ví dụ: 'KHO1-T2-K01').
        /// </summary>
        [StringLength(30, ErrorMessage = "Tối đa 30 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string LocationCode { get; set; } = string.Empty;

        /// <summary>
        /// Tên vị trí (Bắt buộc, tối đa 150 ký tự).
        /// </summary>
        [StringLength(150, ErrorMessage = "Tối đa 150 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string LocationName { get; set; } = string.Empty;

        /// <summary>
        /// Tầng / Lầu đặt giá sách (Tùy chọn, tối đa 30 ký tự).
        /// </summary>
        [StringLength(30, ErrorMessage = "Tối đa 30 ký tự.")]
        public string? Floor { get; set; }

        /// <summary>
        /// Phòng đọc / Kho phòng (Tùy chọn, tối đa 50 ký tự).
        /// </summary>
        [StringLength(50, ErrorMessage = "Tối đa 50 ký tự.")]
        public string? Room { get; set; }

        /// <summary>
        /// Giá / Kệ sách (Tùy chọn, tối đa 50 ký tự).
        /// </summary>
        [StringLength(50, ErrorMessage = "Tối đa 50 ký tự.")]
        public string? Shelf { get; set; }

        /// <summary>
        /// Mô tả chi tiết thêm về vị trí (Tùy chọn, tối đa 300 ký tự).
        /// </summary>
        [StringLength(300, ErrorMessage = "Tối đa 300 ký tự.")]
        public string? Description { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (Mặc định: true).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
