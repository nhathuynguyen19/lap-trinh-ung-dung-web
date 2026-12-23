using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Hợp đồng dữ liệu Bản sao sách (BookCopies): danh sách theo đầu sách,
    /// chi tiết, thêm, sửa barcode/vị trí/trạng thái/tình trạng và xóa có kiểm tra lịch sử.
    /// </summary>
    public interface IBookCopyRepository
    {
        Task<IEnumerable<BookCopyDTO>> ListByBookAsync(int bookId);

        /// <summary>Chi tiết một bản sao kèm đầu sách, vị trí và phiếu đang mượn.</summary>
        Task<BookCopyDTO?> GetAsync(int bookCopyId);

        Task<int> AddAsync(int bookId, string barcode);

        /// <summary>Thêm bản sao kèm vị trí, trạng thái và tình trạng ban đầu.</summary>
        Task<int> AddAsync(BookCopy data);

        /// <summary>Cập nhật barcode, vị trí, ngày/giá nhập, tình trạng, trạng thái và ghi chú.</summary>
        Task<bool> UpdateAsync(BookCopy data);

        /// <summary>Barcode đã tồn tại ở bản sao khác chưa.</summary>
        Task<bool> BarcodeExistsAsync(string barcode, int excludeBookCopyId);

        /// <summary>Bản sao đã có lịch sử mượn chưa.</summary>
        Task<bool> IsUsedAsync(int bookCopyId);

        Task<bool> DeleteAsync(int bookCopyId);
    }
}
