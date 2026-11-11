using System.ComponentModel.DataAnnotations;
using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Categories (Thể loại / Danh mục sách).
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho thể loại.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Tên thể loại (Bắt buộc, tối đa 150 ký tự).
        /// </summary>
        [StringLength(150, ErrorMessage = "Tối đa 150 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến CategoryId của thể loại cha (Tùy chọn, phục vụ cấu trúc cây danh mục).
        /// </summary>
        public int? ParentCategoryId { get; set; }

        /// <summary>
        /// Mô tả chi tiết về thể loại (Tùy chọn, tối đa 500 ký tự).
        /// </summary>
        [StringLength(500, ErrorMessage = "Tối đa 500 ký tự.")]
        public string? Description { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (Mặc định: true).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
