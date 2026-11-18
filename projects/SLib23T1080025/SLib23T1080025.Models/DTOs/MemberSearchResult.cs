using System.Collections.Generic;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// Kết quả tìm kiếm thành viên có phân trang, đơn giản và không thay đổi sau khi tạo.
    /// </summary>
    public sealed class MemberSearchResult
    {
        /// <summary>
        /// Danh sách thành viên trong trang hiện tại.
        /// </summary>
        public IReadOnlyList<MemberDTO> Items { get; init; } = System.Array.Empty<MemberDTO>();

        /// <summary>
        /// Tổng số bản ghi thỏa mãn bộ lọc.
        /// </summary>
        public int TotalCount { get; init; }

        /// <summary>
        /// Số trang hiện tại (bắt đầu từ 1).
        /// </summary>
        public int Page { get; init; }

        /// <summary>
        /// Số bản ghi trên mỗi trang.
        /// </summary>
        public int PageSize { get; init; }

        /// <summary>
        /// Tổng số trang, tính toán từ TotalCount và PageSize.
        /// </summary>
        public int TotalPages => PageSize > 0 ? (int)System.Math.Ceiling((double)TotalCount / PageSize) : 0;
    }
}
