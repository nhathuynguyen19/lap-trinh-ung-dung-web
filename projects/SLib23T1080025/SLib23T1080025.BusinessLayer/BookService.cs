using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer
{
    /// <summary>
    /// Kiểm tra dữ liệu và điều phối các thao tác nghiệp vụ liên quan đến đầu sách.
    /// </summary>
    public class BookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IPublisherRepository _publisherRepository;
        private readonly ILanguageRepository _languageRepository;

        /// <summary>
        /// Khởi tạo dịch vụ với các repository truy xuất dữ liệu đầu sách và danh mục liên quan.
        /// </summary>
        public BookService(
            IBookRepository bookRepository,
            IAuthorRepository authorRepository,
            ICategoryRepository categoryRepository,
            IPublisherRepository publisherRepository,
            ILanguageRepository languageRepository)
        {
            _bookRepository = bookRepository
                ?? throw new ArgumentException("Repository đầu sách không được null.");
            _authorRepository = authorRepository
                ?? throw new ArgumentException("Repository tác giả không được null.");
            _categoryRepository = categoryRepository
                ?? throw new ArgumentException("Repository phân loại không được null.");
            _publisherRepository = publisherRepository
                ?? throw new ArgumentException("Repository nhà xuất bản không được null.");
            _languageRepository = languageRepository
                ?? throw new ArgumentException("Repository ngôn ngữ không được null.");
        }

        /// <summary>
        /// Lấy danh sách toàn bộ đầu sách.
        /// </summary>
        public Task<IEnumerable<Book>> ListAsync()
        {
            return _bookRepository.ListAsync();
        }

        /// <summary>
        /// Tìm kiếm đầu sách theo phân loại, nhà xuất bản, ngôn ngữ, từ khóa
        /// (tiêu đề, phụ đề hoặc tên tác giả), có phân trang.
        /// </summary>
        public Task<BookSearchResult> SearchAsync(int? categoryId, int? publisherId, int? languageId, string? keyword, int page = 1, int pageSize = 10)
        {
            if (page < 1)
                page = 1;
            if (pageSize != 10 && pageSize != 25 && pageSize != 50 && pageSize != 100)
                pageSize = 10;

            return _bookRepository.SearchAsync(categoryId, publisherId, languageId, keyword?.Trim(), page, pageSize);
        }

        /// <summary>
        /// Lấy đầu sách theo ID; ném ngoại lệ nếu ID không hợp lệ hoặc đầu sách không tồn tại.
        /// </summary>
        public async Task<Book> GetAsync(int id)
        {
            ValidateId(id);
            return await _bookRepository.GetAsync(id)
                ?? throw new KeyNotFoundException("Đầu sách không tồn tại.");
        }

        /// <summary>
        /// Lấy chi tiết một đầu sách để hiển thị; ném ngoại lệ nếu không tồn tại.
        /// </summary>
        public async Task<BookDTO> GetDetailAsync(int id)
        {
            ValidateId(id);
            return await _bookRepository.GetDetailAsync(id)
                ?? throw new KeyNotFoundException("Đầu sách không tồn tại.");
        }

        /// <summary>
        /// Lấy toàn bộ dữ liệu màn hình cập nhật đầu sách: đầu sách, 2 danh sách
        /// tác giả (đã gán / chưa gán), 2 danh sách phân loại (đã gán / chưa gán)
        /// và danh sách nhà xuất bản, ngôn ngữ đang hoạt động đổ combobox.
        /// </summary>
        public async Task<BookEditData> GetEditDataAsync(int id)
        {
            Book book = await GetAsync(id);

            var assignedAuthors = (await _bookRepository.ListAuthorsAsync(id)).ToList();
            var assignedAuthorIds = assignedAuthors.Select(a => a.AuthorId).ToHashSet();
            var availableAuthors = (await _authorRepository.ListAsync())
                .Where(a => a.IsActive && !assignedAuthorIds.Contains(a.AuthorId))
                .OrderBy(a => a.AuthorName)
                .ToList();

            var assignedCategories = (await _bookRepository.ListCategoriesAsync(id)).ToList();
            var assignedCategoryIds = assignedCategories.Select(c => c.CategoryId).ToHashSet();
            var availableCategories = (await _categoryRepository.ListAsync())
                .Where(c => c.IsActive && !assignedCategoryIds.Contains(c.CategoryId))
                .OrderBy(c => c.CategoryName)
                .ToList();

            return new BookEditData
            {
                Book = book,
                AssignedAuthors = assignedAuthors,
                AvailableAuthors = availableAuthors,
                AssignedCategories = assignedCategories,
                AvailableCategories = availableCategories,
                Publishers = (await ListPublishersAsync()).ToList(),
                Languages = (await ListLanguagesAsync()).ToList()
            };
        }

        /// <summary>
        /// Lấy danh sách nhà xuất bản đang hoạt động, đổ combobox.
        /// </summary>
        public async Task<IEnumerable<Publisher>> ListPublishersAsync()
        {
            return (await _publisherRepository.ListAsync())
                .Where(p => p.IsActive)
                .OrderBy(p => p.PublisherName);
        }

        /// <summary>
        /// Lấy danh sách ngôn ngữ đang hoạt động, đổ combobox.
        /// </summary>
        public async Task<IEnumerable<Language>> ListLanguagesAsync()
        {
            return (await _languageRepository.ListAsync())
                .Where(l => l.IsActive)
                .OrderBy(l => l.LanguageName);
        }

        /// <summary>
        /// Lấy danh sách phân loại đang hoạt động, đổ combobox lọc.
        /// </summary>
        public async Task<IEnumerable<Category>> ListCategoriesAsync()
        {
            return (await _categoryRepository.ListAsync())
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryName);
        }

        /// <summary>Lấy tác giả đang hoạt động để gán ngay khi thêm/sửa sách.</summary>
        public async Task<IEnumerable<Author>> ListAuthorsAsync()
        {
            return (await _authorRepository.ListAsync())
                .Where(a => a.IsActive)
                .OrderBy(a => a.AuthorName);
        }

        /// <summary>
        /// Kiểm tra dữ liệu, thêm đầu sách (chỉ thông tin cơ bản ở màn hình thêm mới)
        /// và trả về ID được tạo.
        /// </summary>
        public async Task<int> AddAsync(Book data)
        {
            await ValidateBookAsync(data);
            data.CreatedAt = DateTime.UtcNow;
            data.UpdatedAt = null;
            data.IsActive = true;

            int id = await _bookRepository.AddAsync(data);
            if (id <= 0)
                throw new ArgumentException("Không thể thêm đầu sách.");

            return id;
        }

        /// <summary>
        /// Thêm đầu sách và gán tác giả/phân loại ngay trong cùng luồng nhập liệu.
        /// Mọi lựa chọn được kiểm tra trước khi ghi sách để tránh tạo sách dở dang;
        /// tên tác giả mới (nếu có) được tạo hoặc tái sử dụng nếu đã tồn tại.
        /// </summary>
        public async Task<int> AddWithAssignmentsAsync(
            Book data,
            IEnumerable<int>? authorIds,
            IEnumerable<int>? categoryIds,
            string? newAuthorName = null)
        {
            await ValidateBookAsync(data);
            var authors = (authorIds ?? Enumerable.Empty<int>()).Distinct().ToList();
            var categories = (categoryIds ?? Enumerable.Empty<int>()).Distinct().ToList();
            await ValidateAssignmentsAsync(authors, categories);

            if (!string.IsNullOrWhiteSpace(newAuthorName))
            {
                int newAuthorId = await QuickAddAuthorAsync(newAuthorName);
                if (!authors.Contains(newAuthorId))
                    authors.Add(newAuthorId);
            }

            int id = await AddAsync(data);
            try
            {
                await SyncAuthorsAsync(id, authors);
                await SyncCategoriesAsync(id, categories);
            }
            catch
            {
                // Bù trừ an toàn: không để lại đầu sách hoạt động khi gán liên kết thất bại.
                data.BookId = id;
                data.IsActive = false;
                data.UpdatedAt = DateTime.UtcNow;
                await _bookRepository.UpdateAsync(data);
                throw;
            }
            return id;
        }

        private async Task ValidateAssignmentsAsync(IEnumerable<int> authorIds, IEnumerable<int> categoryIds)
        {
            foreach (int authorId in authorIds)
            {
                var author = await _authorRepository.GetAsync(authorId)
                    ?? throw new KeyNotFoundException("Tác giả đã chọn không tồn tại.");
                if (!author.IsActive)
                    throw new ArgumentException($"Tác giả '{author.AuthorName}' đang ngừng hoạt động.");
            }
            foreach (int categoryId in categoryIds)
            {
                var category = await _categoryRepository.GetAsync(categoryId)
                    ?? throw new KeyNotFoundException("Phân loại đã chọn không tồn tại.");
                if (!category.IsActive)
                    throw new ArgumentException($"Phân loại '{category.CategoryName}' đang ngừng hoạt động.");
            }
        }

        /// <summary>
        /// Kiểm tra dữ liệu và sự tồn tại của đầu sách trước khi cập nhật,
        /// đồng thời đồng bộ 2 danh sách tác giả và phân loại theo lựa chọn mới.
        /// </summary>
        public async Task<bool> UpdateAsync(Book data, IEnumerable<int> authorIds, IEnumerable<int> categoryIds)
        {
            await ValidateBookAsync(data, data.BookId);
            Book existing = await GetAsync(data.BookId);

            data.CreatedAt = existing.CreatedAt;
            data.UpdatedAt = DateTime.UtcNow;

            if (!await _bookRepository.UpdateAsync(data))
                throw new ArgumentException("Không thể cập nhật đầu sách.");

            await SyncAuthorsAsync(data.BookId, authorIds ?? Enumerable.Empty<int>());
            await SyncCategoriesAsync(data.BookId, categoryIds ?? Enumerable.Empty<int>());

            return true;
        }

        /// <summary>
        /// Thêm nhanh một tác giả chỉ bằng tên (dùng ở màn hình cập nhật đầu sách)
        /// và trả về ID được tạo.
        /// </summary>
        public async Task<int> QuickAddAuthorAsync(string authorName)
        {
            if (string.IsNullOrWhiteSpace(authorName))
                throw new ArgumentException("Tên tác giả không được để trống.");

            string name = authorName.Trim();
            if (name.Length > 200)
                throw new ArgumentException("Tên tác giả không được vượt quá 200 ký tự.");

            var existing = (await _authorRepository.ListAsync())
                .FirstOrDefault(a => string.Equals(a.AuthorName?.Trim(), name, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                if (!existing.IsActive)
                    throw new ArgumentException($"Tác giả '{existing.AuthorName}' đã tồn tại nhưng đang ngừng hoạt động.");
                return existing.AuthorId;
            }

            int id = await _authorRepository.AddAsync(new Author { AuthorName = name, IsActive = true });
            if (id <= 0)
                throw new ArgumentException("Không thể thêm tác giả.");

            return id;
        }

        /// <summary>
        /// Gán một tác giả vào đầu sách.
        /// </summary>
        public async Task<bool> AddAuthorAsync(int bookId, int authorId)
        {
            await GetAsync(bookId);
            var author = await _authorRepository.GetAsync(authorId)
                ?? throw new KeyNotFoundException("Tác giả không tồn tại.");

            var assigned = (await _bookRepository.ListAuthorsAsync(bookId))
                .Select(a => a.AuthorId).ToHashSet();
            if (assigned.Contains(authorId))
                throw new ArgumentException("Tác giả đã được gán cho đầu sách này.");

            if (!await _bookRepository.AddAuthorAsync(bookId, authorId))
                throw new ArgumentException("Không thể gán tác giả.");

            return true;
        }

        /// <summary>
        /// Gỡ một tác giả khỏi đầu sách.
        /// </summary>
        public async Task<bool> RemoveAuthorAsync(int bookId, int authorId)
        {
            await GetAsync(bookId);

            if (!await _bookRepository.RemoveAuthorAsync(bookId, authorId))
                throw new ArgumentException("Không thể gỡ tác giả.");

            return true;
        }

        /// <summary>
        /// Gán một phân loại vào đầu sách.
        /// </summary>
        public async Task<bool> AddCategoryAsync(int bookId, int categoryId)
        {
            await GetAsync(bookId);
            var category = await _categoryRepository.GetAsync(categoryId)
                ?? throw new KeyNotFoundException("Phân loại không tồn tại.");

            var assigned = (await _bookRepository.ListCategoriesAsync(bookId))
                .Select(c => c.CategoryId).ToHashSet();
            if (assigned.Contains(categoryId))
                throw new ArgumentException("Phân loại đã được gán cho đầu sách này.");

            if (!await _bookRepository.AddCategoryAsync(bookId, categoryId))
                throw new ArgumentException("Không thể gán phân loại.");

            return true;
        }

        /// <summary>
        /// Gỡ một phân loại khỏi đầu sách.
        /// </summary>
        public async Task<bool> RemoveCategoryAsync(int bookId, int categoryId)
        {
            await GetAsync(bookId);

            if (!await _bookRepository.RemoveCategoryAsync(bookId, categoryId))
                throw new ArgumentException("Không thể gỡ phân loại.");

            return true;
        }

        /// <summary>
        /// Xóa mềm đầu sách: chỉ đặt IsActive = false, không xóa vật lý,
        /// không xóa hoặc thay đổi các bản sao và lịch sử mượn.
        /// </summary>
        public async Task<bool> SoftDeleteBookAsync(int id)
        {
            Book book = await GetAsync(id);
            book.IsActive = false;
            book.UpdatedAt = DateTime.UtcNow;

            if (!await _bookRepository.UpdateAsync(book))
                throw new ArgumentException("Không thể xóa đầu sách.");

            return true;
        }

        private async Task SyncAuthorsAsync(int bookId, IEnumerable<int> authorIds)
        {
            var wanted = authorIds.Distinct().ToList();
            await ValidateAssignmentsAsync(wanted, Enumerable.Empty<int>());

            var current = (await _bookRepository.ListAuthorsAsync(bookId))
                .Select(a => a.AuthorId).ToHashSet();

            foreach (int authorId in wanted)
            {
                if (!current.Contains(authorId))
                    await _bookRepository.AddAuthorAsync(bookId, authorId);
            }

            foreach (int authorId in current)
            {
                if (!wanted.Contains(authorId))
                    await _bookRepository.RemoveAuthorAsync(bookId, authorId);
            }
        }

        private async Task SyncCategoriesAsync(int bookId, IEnumerable<int> categoryIds)
        {
            var wanted = categoryIds.Distinct().ToList();
            await ValidateAssignmentsAsync(Enumerable.Empty<int>(), wanted);

            var current = (await _bookRepository.ListCategoriesAsync(bookId))
                .Select(c => c.CategoryId).ToHashSet();

            foreach (int categoryId in wanted)
            {
                if (!current.Contains(categoryId))
                    await _bookRepository.AddCategoryAsync(bookId, categoryId);
            }

            foreach (int categoryId in current)
            {
                if (!wanted.Contains(categoryId))
                    await _bookRepository.RemoveCategoryAsync(bookId, categoryId);
            }
        }

        private static void ValidateId(int id)
        {
            if (id <= 0)
                throw new KeyNotFoundException("ID đầu sách phải lớn hơn 0.");
        }

        private static void ValidateBook(Book data)
        {
            if (data is null)
                throw new ArgumentException("Dữ liệu đầu sách không được null.");

            if (string.IsNullOrWhiteSpace(data.Title))
                throw new ArgumentException("Tiêu đề sách không được để trống.");

            string title = data.Title.Trim();
            if (title.Length > 300)
                throw new ArgumentException("Tiêu đề sách không được vượt quá 300 ký tự.");

            if (data.Subtitle is not null && data.Subtitle.Length > 300)
                throw new ArgumentException("Phụ đề sách không được vượt quá 300 ký tự.");

            if (data.ISBN is not null && data.ISBN.Length > 20)
                throw new ArgumentException("ISBN không được vượt quá 20 ký tự.");

            if (data.Edition is not null && data.Edition.Length > 50)
                throw new ArgumentException("Phiên bản không được vượt quá 50 ký tự.");

            if (data.CoverImagePath is not null && data.CoverImagePath.Length > 500)
                throw new ArgumentException("Đường dẫn ảnh bìa không được vượt quá 500 ký tự.");

            if (data.PublicationYear.HasValue
                && (data.PublicationYear.Value < 1000 || data.PublicationYear.Value > DateTime.Now.Year + 1))
                throw new ArgumentException($"Năm xuất bản phải từ 1000 đến {DateTime.Now.Year + 1}.");

            if (data.PageCount.HasValue && data.PageCount.Value <= 0)
                throw new ArgumentException("Số trang phải lớn hơn 0.");

            data.Title = title;
            data.Subtitle = string.IsNullOrWhiteSpace(data.Subtitle) ? null : data.Subtitle.Trim();
            data.ISBN = string.IsNullOrWhiteSpace(data.ISBN) ? null : data.ISBN.Trim().Replace("-","").Replace(" ","").ToUpperInvariant();
            data.Edition = string.IsNullOrWhiteSpace(data.Edition) ? null : data.Edition.Trim();
            data.CoverImagePath = string.IsNullOrWhiteSpace(data.CoverImagePath) ? null : data.CoverImagePath.Trim();
            data.Description = string.IsNullOrWhiteSpace(data.Description) ? null : data.Description.Trim();
        }

        private async Task ValidateBookAsync(Book data, int excludeBookId = 0)
        {
            ValidateBook(data);

            if (data.ISBN is not null && await _bookRepository.IsbnExistsAsync(data.ISBN, excludeBookId))
                throw new ArgumentException("Mã ISBN đã tồn tại trong hệ thống.");

            if (data.PublisherId.HasValue)
            {
                var publisher = await _publisherRepository.GetAsync(data.PublisherId.Value)
                    ?? throw new KeyNotFoundException("Nhà xuất bản không tồn tại.");
            }

            if (data.LanguageId.HasValue)
            {
                var language = await _languageRepository.GetAsync(data.LanguageId.Value)
                    ?? throw new KeyNotFoundException("Ngôn ngữ không tồn tại.");
            }
        }
    }
}
