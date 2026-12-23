namespace SLib23T1080025.Models.DTOs;

/// <summary>
/// Một dòng lịch sử mượn của độc giả (một LoanItem kèm phiếu, bản sao và đầu sách).
/// Ngày quá hạn và tiền phạt được tính nhất quán với LoanFineRules dùng ở Trả sách.
/// </summary>
public class MemberLoanHistoryItemDTO
{
    public int LoanId { get; set; }
    public string LoanCode { get; set; } = "";
    public DateTime BorrowedAt { get; set; }
    public string LoanStatus { get; set; } = "";
    public int LoanItemId { get; set; }
    public int BookCopyId { get; set; }
    public string Barcode { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string ItemStatus { get; set; } = "";
    public string? ReturnCondition { get; set; }

    public bool IsCurrent => ReturnedAt is null && ItemStatus == "Borrowed";

    /// <summary>Số ngày quá hạn: đang mượn tính tới hôm nay, đã trả tính tới ngày trả.</summary>
    public int OverdueDays
    {
        get
        {
            var end = (ReturnedAt ?? DateTime.Today).Date;
            return Math.Max(0, (end - DueAt.Date).Days);
        }
    }

    public bool IsOverdue => OverdueDays > 0;

    /// <summary>Tiền phạt của dòng này: đang mượn là phạt dự kiến, đã trả là phạt đã phát sinh.</summary>
    public decimal Fine => OverdueDays * LoanFineRules.FinePerDay;
}

/// <summary>
/// Hồ sơ chi tiết độc giả: thông tin thẻ, chính sách loại độc giả,
/// sách đang mượn, toàn bộ lịch sử, quá hạn và tiền phạt.
/// </summary>
public class MemberDetailsDTO
{
    public MemberDTO Member { get; set; } = new();
    public int MaxActiveLoans { get; set; }
    public int LoanPeriodDays { get; set; }
    public List<MemberLoanHistoryItemDTO> CurrentLoans { get; set; } = new();
    public List<MemberLoanHistoryItemDTO> History { get; set; } = new();

    public int ActiveItemCount => CurrentLoans.Count;
    public int OverdueItemCount => CurrentLoans.Count(x => x.IsOverdue);
    public int RemainingQuota => Math.Max(0, MaxActiveLoans - ActiveItemCount);
    public decimal CurrentFine => CurrentLoans.Sum(x => x.Fine);
    public int TotalLoanCount => History.Select(x => x.LoanId).Distinct().Count();
    public int ReturnedItemCount => History.Count(x => x.ReturnedAt is not null);
    public decimal HistoricalFine => History.Where(x => x.ReturnedAt is not null).Sum(x => x.Fine);

    /// <summary>Lý do độc giả chưa mượn tiếp được; null khi được phép mượn.</summary>
    public string? BlockedReason =>
        Member.MemberStatus != "Active" ? $"Thẻ độc giả đang ở trạng thái {Member.MemberStatus}." :
        Member.ExpiredAt is { } expiry && expiry < DateOnly.FromDateTime(DateTime.Today)
            ? $"Thẻ độc giả đã hết hạn ngày {expiry:dd/MM/yyyy}." :
        OverdueItemCount > 0 ? $"Độc giả đang có {OverdueItemCount} cuốn quá hạn, cần trả trước khi mượn tiếp." :
        RemainingQuota == 0 ? $"Độc giả đã đạt giới hạn {MaxActiveLoans} cuốn đang mượn." : null;
}
