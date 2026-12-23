using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer
{
    /// <summary>
    /// Nghiệp vụ bản sao sách theo đầu sách: danh sách, thêm, sửa
    /// barcode/vị trí/trạng thái/tình trạng và xóa có kiểm tra lịch sử mượn.
    /// Bản sao đang được mượn không đổi trạng thái thủ công và không bị xóa;
    /// bản sao đã có lịch sử mượn chỉ được chuyển Withdrawn/Lost, không xóa cứng.
    /// </summary>
    public class BookCopyService
    {
        private static readonly HashSet<string> AcceptedStatuses = new(StringComparer.Ordinal)
        {
            "Available", "OnLoan", "Reserved", "Lost", "Withdrawn"
        };

        private static readonly HashSet<string> AcceptedConditions = new(StringComparer.Ordinal)
        {
            "New", "Good", "Fair", "Damaged"
        };

        private readonly IBookCopyRepository _bookCopyRepository;
        private readonly IBookRepository _bookRepository;

        public BookCopyService(
            IBookCopyRepository bookCopyRepository,
            IBookRepository bookRepository)
        {
            _bookCopyRepository = bookCopyRepository
                ?? throw new Exception("Repository bản sao sách không được null.");
            _bookRepository = bookRepository
                ?? throw new Exception("Repository đầu sách không được null.");
        }

        public async Task<BookCopyListData> GetListByBookAsync(int bookId)
        {
            if (bookId <= 0)
                throw new KeyNotFoundException("Mã đầu sách phải lớn hơn 0.");

            var book = await _bookRepository.GetAsync(bookId)
                ?? throw new KeyNotFoundException("Đầu sách không tồn tại.");

            var copies = await _bookCopyRepository.ListByBookAsync(bookId);

            return new BookCopyListData
            {
                BookId = book.BookId,
                BookTitle = book.Title,
                Copies = new List<BookCopyDTO>(copies)
            };
        }

        public async Task<BookCopyDTO> GetAsync(int bookCopyId)
        {
            if (bookCopyId <= 0)
                throw new KeyNotFoundException("Mã bản sao không hợp lệ.");

            return await _bookCopyRepository.GetAsync(bookCopyId)
                ?? throw new KeyNotFoundException("Không tìm thấy bản sao sách.");
        }

        public async Task<int> AddAsync(int bookId, string barcode) =>
            await AddAsync(new BookCopy { BookId = bookId, Barcode = barcode });

        public async Task<int> AddAsync(BookCopy data)
        {
            ArgumentNullException.ThrowIfNull(data);
            if (data.BookId <= 0)
                throw new KeyNotFoundException("Mã đầu sách phải lớn hơn 0.");
            _ = await _bookRepository.GetAsync(data.BookId)
                ?? throw new KeyNotFoundException("Đầu sách không tồn tại.");

            Validate(data);
            if (data.CopyStatus == "OnLoan")
                throw new ArgumentException(
                    "Bản sao mới không thể ở trạng thái Đang mượn; hãy tạo phiếu mượn để chuyển trạng thái.");
            await EnsureBarcodeUniqueAsync(data.Barcode, excludeBookCopyId: 0);

            return await _bookCopyRepository.AddAsync(data);
        }

        public async Task<bool> UpdateAsync(BookCopy data)
        {
            ArgumentNullException.ThrowIfNull(data);
            var current = await GetAsync(data.BookCopyId);
            data.BookId = current.BookId;
            Validate(data);

            if (current.IsOnLoan && data.CopyStatus != current.CopyStatus)
                throw new InvalidOperationException(
                    $"Bản sao đang được mượn theo phiếu {current.ActiveLoanCode}; " +
                    "hãy trả sách trước khi đổi trạng thái thủ công.");
            if (!current.IsOnLoan && data.CopyStatus == "OnLoan")
                throw new ArgumentException(
                    "Không đặt Đang mượn thủ công; hãy tạo phiếu mượn để hệ thống ghi lịch sử.");
            await EnsureBarcodeUniqueAsync(data.Barcode, data.BookCopyId);

            return await _bookCopyRepository.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa cứng chỉ khi bản sao chưa từng được mượn. Đã có lịch sử thì
        /// hướng dẫn chuyển trạng thái Withdrawn/Lost để giữ dấu vết.
        /// Trả về BookId để controller quay lại danh sách đúng đầu sách.
        /// </summary>
        public async Task<int> DeleteAsync(int bookCopyId)
        {
            var current = await GetAsync(bookCopyId);
            if (current.IsOnLoan)
                throw new InvalidOperationException(
                    $"Bản sao đang được mượn theo phiếu {current.ActiveLoanCode}, không thể xóa.");
            if (await _bookCopyRepository.IsUsedAsync(bookCopyId))
                throw new InvalidOperationException(
                    "Bản sao đã có lịch sử mượn nên không xóa cứng được. " +
                    "Hãy sửa trạng thái thành Đã rút khỏi lưu thông (Withdrawn) hoặc Đã mất (Lost).");

            await _bookCopyRepository.DeleteAsync(bookCopyId);
            return current.BookId;
        }

        private async Task EnsureBarcodeUniqueAsync(string barcode, int excludeBookCopyId)
        {
            if (await _bookCopyRepository.BarcodeExistsAsync(barcode, excludeBookCopyId))
                throw new ArgumentException($"Mã vạch '{barcode}' đã được dùng cho bản sao khác.");
        }

        private static void Validate(BookCopy data)
        {
            if (string.IsNullOrWhiteSpace(data.Barcode))
                throw new ArgumentException("Mã vạch không được để trống.");
            data.Barcode = data.Barcode.Trim();
            if (data.Barcode.Length > 50)
                throw new ArgumentException("Mã vạch không quá 50 ký tự.");
            if (data.LocationId is <= 0)
                throw new ArgumentException("Vị trí lưu trữ không hợp lệ.");
            if (string.IsNullOrWhiteSpace(data.CopyStatus) || !AcceptedStatuses.Contains(data.CopyStatus))
                throw new ArgumentException("Trạng thái bản sao không hợp lệ.");
            if (string.IsNullOrWhiteSpace(data.CopyCondition) || !AcceptedConditions.Contains(data.CopyCondition))
                throw new ArgumentException("Tình trạng bản sao không hợp lệ.");
            if (data.AcquisitionPrice is < 0)
                throw new ArgumentException("Giá nhập không được âm.");
            if (data.AcquisitionDate is { } date && date > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Ngày nhập không được trong tương lai.");
            data.Notes = string.IsNullOrWhiteSpace(data.Notes) ? null : data.Notes.Trim();
            if (data.Notes is { Length: > 500 })
                throw new ArgumentException("Ghi chú không quá 500 ký tự.");
        }
    }
}
