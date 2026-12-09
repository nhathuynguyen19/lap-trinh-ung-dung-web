using System;
using System.Collections.Generic;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// Kết quả tìm kiếm đầu sách có phân trang (theo mẫu MemberSearchResult của dự án).
    /// </summary>
    public class BookSearchResult
    {
        /// <summary>
        /// Các đầu sách thuộc trang hiện tại.
        /// </summary>
        public IReadOnlyList<BookDTO> Items { get; set; } = Array.Empty<BookDTO>();

        /// <summary>
        /// Tổng số đầu sách thỏa điều kiện lọc (không tính phân trang).
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Số trang hiện tại (bắt đầu từ 1).
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Số mẫu trên mỗi trang (10 / 25 / 50 / 100).
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Tổng số trang.
        /// </summary>
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
