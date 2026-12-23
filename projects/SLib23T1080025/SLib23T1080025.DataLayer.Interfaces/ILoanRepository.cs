using SLib23T1080025.Models.DTOs;
namespace SLib23T1080025.DataLayer.Interfaces;
public interface ILoanRepository
{
    Task<List<MemberLoanCardDTO>> SearchMembersAsync(string keyword);
    Task<MemberLoanCardDTO?> GetMemberCardAsync(int memberId);
    Task<CopyQueueItemDTO?> FindCopyByBarcodeAsync(string barcode);
    Task<BorrowResultDTO> CreateLoanAsync(int memberId, IReadOnlyList<string> barcodes, string? notes);
    Task<List<ActiveLoanDTO>> FindActiveLoansAsync(string keyword);
    Task<ReturnResultDTO> CompleteReturnAsync(int loanId, IReadOnlyList<int> loanItemIds, string? condition);
    Task<List<ActiveLoanDTO>> ListRecentLoansAsync(int take = 10);
    Task<DashboardStatsDTO> GetDashboardStatsAsync();
}
