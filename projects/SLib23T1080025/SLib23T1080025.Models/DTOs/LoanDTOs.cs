namespace SLib23T1080025.Models.DTOs;

public class MemberLoanCardDTO
{
    public int MemberId { get; set; }
    public string MemberCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string MemberTypeName { get; set; } = "";
    public string MemberStatus { get; set; } = "";
    public DateOnly? ExpiredAt { get; set; }
    public int MaxActiveLoans { get; set; }
    public int LoanPeriodDays { get; set; }
    public int ActiveItemCount { get; set; }
    public int OverdueItemCount { get; set; }
    public int RemainingQuota => Math.Max(0, MaxActiveLoans - ActiveItemCount);
    public string? BlockedReason =>
        MemberStatus != "Active" ? $"Thẻ độc giả đang ở trạng thái {MemberStatus}." :
        ExpiredAt is { } e && e < DateOnly.FromDateTime(DateTime.Today) ? $"Thẻ độc giả đã hết hạn ngày {e:dd/MM/yyyy}." :
        OverdueItemCount > 0 ? $"Độc giả đang có {OverdueItemCount} cuốn quá hạn, cần trả trước khi mượn tiếp." :
        RemainingQuota == 0 ? $"Độc giả đã đạt giới hạn {MaxActiveLoans} cuốn đang mượn." : null;
}

public class CopyQueueItemDTO
{
    public int BookCopyId { get; set; }
    public string Barcode { get; set; } = "";
    public string Title { get; set; } = "";
    public string CopyStatus { get; set; } = "";
    public string CopyCondition { get; set; } = "";
    public string? LocationName { get; set; }
    public bool IsReady => CopyStatus == "Available";
    public string StatusText => IsReady ? "Sẵn sàng mượn" : $"Không mượn được: {CopyStatus}";
}

public class BorrowResultDTO
{
    public string LoanCode { get; set; } = "";
    public string MemberName { get; set; } = "";
    public DateTime BorrowedAt { get; set; }
    public DateTime DueAt { get; set; }
    public int ItemCount { get; set; }
}

public class ActiveLoanDTO
{
    public int LoanId { get; set; }
    public string LoanCode { get; set; } = "";
    public string MemberCode { get; set; } = "";
    public string MemberName { get; set; } = "";
    public DateTime BorrowedAt { get; set; }
    public List<ReturnItemDTO> Items { get; set; } = new();
}

public class ReturnItemDTO
{
    public int LoanItemId { get; set; }
    public string Barcode { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTime DueAt { get; set; }
    public int OverdueDays => Math.Max(0, (DateTime.Today - DueAt.Date).Days);
    public decimal Fine => OverdueDays * LoanFineRules.FinePerDay;
}

public static class LoanFineRules
{
    public const decimal FinePerDay = 2000m;
}

public class ReturnResultDTO
{
    public string LoanCode { get; set; } = "";
    public int ReturnedCount { get; set; }
    public int RemainingCount { get; set; }
    public decimal TotalFine { get; set; }
    public bool LoanCompleted { get; set; }
}

public class DashboardStatsDTO{public int TotalBooks{get;set;}public int AvailableCopies{get;set;}public int TotalMembers{get;set;}public int ActiveLoans{get;set;}public int OverdueItems{get;set;}public int DueTodayItems{get;set;}public int ReturnedTodayItems{get;set;}public int WorkingEmployees{get;set;}}
