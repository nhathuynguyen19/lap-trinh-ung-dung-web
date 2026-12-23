using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
namespace SLib23T1080025.BusinessLayer;

public class LoanService(ILoanRepository repository)
{
    public Task<List<MemberLoanCardDTO>> SearchMembersAsync(string? keyword)
        => string.IsNullOrWhiteSpace(keyword) ? Task.FromResult(new List<MemberLoanCardDTO>())
           : repository.SearchMembersAsync(keyword.Trim());

    public async Task<MemberLoanCardDTO> GetMemberCardAsync(int memberId)
        => await repository.GetMemberCardAsync(memberId) ?? throw new InvalidOperationException("Không tìm thấy độc giả.");

    public async Task<List<CopyQueueItemDTO>> BuildQueueAsync(IEnumerable<string>? barcodes)
    {
        var queue = new List<CopyQueueItemDTO>();
        foreach (var barcode in (barcodes ?? []).Select(b => b.Trim()).Where(b => b.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var copy = await repository.FindCopyByBarcodeAsync(barcode)
                ?? new CopyQueueItemDTO { Barcode = barcode, Title = "Không tìm thấy bản sao", CopyStatus = "NotFound" };
            queue.Add(copy);
        }
        return queue;
    }

    public async Task<BorrowResultDTO> BorrowAsync(int memberId, IEnumerable<string>? barcodes, string? notes)
    {
        var codes = (barcodes ?? []).Select(b => b.Trim()).Where(b => b.Length > 0).ToList();
        if (memberId <= 0) throw new InvalidOperationException("Hãy tìm và chọn độc giả trước khi mượn.");
        if (codes.Count == 0) throw new InvalidOperationException("Hàng đợi trống: hãy quét hoặc nhập mã vạch ít nhất một bản sao.");
        var duplicate = codes.GroupBy(c => c, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (duplicate != null) throw new InvalidOperationException($"Mã vạch {duplicate.Key} bị trùng trong hàng đợi.");
        return await repository.CreateLoanAsync(memberId, codes, string.IsNullOrWhiteSpace(notes) ? null : notes.Trim());
    }

    public Task<List<ActiveLoanDTO>> FindActiveLoansAsync(string? keyword)
        => repository.FindActiveLoansAsync((keyword ?? "").Trim());

    public async Task<ReturnResultDTO> ReturnAsync(int loanId, IEnumerable<int>? itemIds, string? condition)
    {
        var ids = (itemIds ?? []).Where(id => id > 0).Distinct().ToList();
        if (loanId <= 0) throw new InvalidOperationException("Hãy tra cứu và chọn phiếu mượn trước.");
        if (ids.Count == 0) throw new InvalidOperationException("Hãy chọn ít nhất một cuốn để ghi nhận trả.");
        var allowed = new[] { "New", "Good", "Fair", "Damaged" };
        if (!string.IsNullOrWhiteSpace(condition) && !allowed.Contains(condition))
            throw new InvalidOperationException("Tình trạng sách khi trả không hợp lệ.");
        return await repository.CompleteReturnAsync(loanId, ids, string.IsNullOrWhiteSpace(condition) ? null : condition);
    }

    public Task<DashboardStatsDTO> GetDashboardStatsAsync() => repository.GetDashboardStatsAsync();
}
