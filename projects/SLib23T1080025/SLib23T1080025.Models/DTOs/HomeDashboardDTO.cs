using System;
using System.Collections.Generic;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>Số liệu vận hành thật cho trang chủ thư viện.</summary>
    public class HomeDashboardDTO
    {
        public int BookCount { get; set; }
        public int AvailableCopyCount { get; set; }
        public int OnLoanCopyCount { get; set; }
        public int MemberCount { get; set; }
        public int ActiveLoanCount { get; set; }
        public int DueTodayCount { get; set; }
        public int OverdueCount { get; set; }
        public int ReturnedTodayCount { get; set; }
        public int AuthorCount { get; set; }
        public int PublisherCount { get; set; }
        public int CategoryCount { get; set; }
        public int LanguageCount { get; set; }
        public int MemberTypeCount { get; set; }
        public int LocationCount { get; set; }
        public int EmployeeCount { get; set; }
        public List<DashboardDueItemDTO> AttentionItems { get; set; } = new();
    }

    public class DashboardDueItemDTO
    {
        public string LoanCode { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public DateTime DueAt { get; set; }
        public int OverdueDays { get; set; }
    }
}
