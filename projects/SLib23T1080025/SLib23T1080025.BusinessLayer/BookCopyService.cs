using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;

namespace SLib23T1080025.BusinessLayer
{
    /// <summary>
    /// Kiểm tra dữ liệu và điều phối nghiệp vụ chỉ đọc cho bản sao sách của một đầu sách.
    /// Phụ thuộc IBookCopyRepository (danh sách bản sao) và IBookRepository (tồn tại/tiêu đề đầu sách),
    /// không phụ thuộc trực tiếp triển khai PostgreSQL.
    /// </summary>
    public class BookCopyService
    {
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

        /// <summary>
        /// Lấy danh sách bản sao của một đầu sách kèm thông tin đầu sách.
        /// Ném KeyNotFoundException nếu mã đầu sách không hợp lệ hoặc đầu sách không tồn tại.
        /// </summary>
        public async Task<BookCopyListData> GetListByBookAsync(int bookId)
        {
            if (bookId <= 0)
                throw new KeyNotFoundException("Mã đầu sách phải lớn hơn 0.");

            var book = await _bookRepository.GetAsync(bookId)
                ?? throw new KeyNotFoundException("Đầu sách không tồn tại.");

            var copies = (await _bookCopyRepository.ListByBookAsync(bookId));

            return new BookCopyListData
            {
                BookId = book.BookId,
                BookTitle = book.Title,
                Copies = new List<BookCopyDTO>(copies)
            };
        }

        public async Task<int> AddAsync(int bookId, string barcode)
        {
            if (bookId <= 0) throw new KeyNotFoundException("Mã đầu sách phải lớn hơn 0.");
            if (string.IsNullOrWhiteSpace(barcode)) throw new ArgumentException("Mã vạch không được để trống.");
            var book = await _bookRepository.GetAsync(bookId) ?? throw new KeyNotFoundException("Đầu sách không tồn tại.");
            return await _bookCopyRepository.AddAsync(bookId, barcode.Trim());
        }
    }
}
