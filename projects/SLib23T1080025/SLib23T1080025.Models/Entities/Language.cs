using System.ComponentModel.DataAnnotations;
using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Languages (Ngôn ngữ của sách).
    /// </summary>
    public class Language
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho ngôn ngữ.
        /// </summary>
        public int LanguageId { get; set; }

        /// <summary>
        /// Mã ngôn ngữ theo chuẩn (Bắt buộc, duy nhất, ví dụ: 'vi', 'en', 'fr', tối đa 10 ký tự).
        /// </summary>
        [StringLength(10, ErrorMessage = "Tối đa 10 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string LanguageCode { get; set; } = string.Empty;

        /// <summary>
        /// Tên đầy đủ của ngôn ngữ (Bắt buộc, tối đa 100 ký tự).
        /// </summary>
        [StringLength(100, ErrorMessage = "Tối đa 100 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string LanguageName { get; set; } = string.Empty;

        /// <summary>
        /// Trạng thái hoạt động (Mặc định: true).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
