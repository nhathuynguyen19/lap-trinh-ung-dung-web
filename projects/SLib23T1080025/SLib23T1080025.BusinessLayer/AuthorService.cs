using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer
{
    /// <summary>
    /// Kiểm tra dữ liệu và điều phối các thao tác nghiệp vụ liên quan đến tác giả.
    /// </summary>
    public class AuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        /// <summary>
        /// Khởi tạo dịch vụ với repository truy xuất dữ liệu tác giả.
        /// </summary>
        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository
                ?? throw new Exception("Repository tác giả không được null.");
        }

        /// <summary>
        /// Lấy danh sách toàn bộ tác giả.
        /// </summary>
        public Task<IEnumerable<Author>> ListAsync()
        {
            return _authorRepository.ListAsync();
        }
        public Task<IEnumerable<AuthorDTO>> SearchAsync(string? search, string? sort) =>
            _authorRepository.SearchAsync(search?.Trim(), CatalogText.NormalizeSort(sort));
        public async Task<int> UsageCountAsync(int id) { await GetAsync(id); return await _authorRepository.UsageCountAsync(id); }
        public async Task<int> SecondaryUsageCountAsync(int id) { await GetAsync(id); return await _authorRepository.SecondaryUsageCountAsync(id); }

        /// <summary>
        /// Lấy tác giả theo ID; ném ngoại lệ nếu ID không hợp lệ hoặc tác giả không tồn tại.
        /// </summary>
        public async Task<Author> GetAsync(int id)
        {
            ValidateId(id);
            return await _authorRepository.GetAsync(id)
                ?? throw new KeyNotFoundException("Tác giả không tồn tại.");
        }

        /// <summary>
        /// Kiểm tra dữ liệu, thêm tác giả và trả về ID được tạo.
        /// </summary>
        public async Task<int> AddAsync(Author data)
        {
            ValidateAuthor(data);
            await ValidateDuplicateAsync(data);
            int id = await _authorRepository.AddAsync(data);
            if (id <= 0)
                throw new Exception("Không thể thêm tác giả.");

            return id;
        }

        /// <summary>
        /// Kiểm tra dữ liệu và sự tồn tại của tác giả trước khi cập nhật.
        /// </summary>
        public async Task<bool> UpdateAsync(Author data)
        {
            ValidateAuthor(data);
            await GetAsync(data.AuthorId);
            await ValidateDuplicateAsync(data);

            if (!await _authorRepository.UpdateAsync(data))
                throw new Exception("Không thể cập nhật tác giả.");

            return true;
        }

        /// <summary>
        /// Xóa tác giả tồn tại và chưa được tham chiếu bởi sách.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            await GetAsync(id);
            var usage = await _authorRepository.UsageCountAsync(id);
            if (usage > 0)
                throw new CatalogValidationException(nameof(Author.AuthorName),
                    $"Không thể xóa tác giả đang được {usage} đầu sách tham chiếu. Hãy gỡ/chuyển liên kết tác giả hoặc ngừng hoạt động thay vì xóa.");

            if (!await _authorRepository.DeleteAsync(id))
                throw new Exception("Không thể xóa tác giả.");

            return true;
        }

        /// <summary>
        /// Kiểm tra tác giả có tồn tại và có đang được sách tham chiếu hay không.
        /// </summary>
        public async Task<bool> InUsedAsync(int id)
        {
            await GetAsync(id);
            return await _authorRepository.InUsedAsync(id);
        }

        private async Task ValidateDuplicateAsync(Author data)
        {
            var duplicate = (await _authorRepository.ListAsync()).Any(x =>
                x.AuthorId != data.AuthorId
                && CatalogText.Same(x.AuthorName, data.AuthorName)
                && x.BirthDate == data.BirthDate);
            if (duplicate)
                throw new CatalogValidationException(nameof(Author.AuthorName),
                    "Đã có tác giả cùng tên và ngày sinh. Hãy kiểm tra lại để tránh tạo trùng; nếu là người khác, bổ sung ngày sinh phân biệt.");
        }

        private static void ValidateId(int id)
        {
            if (id <= 0)
                throw new KeyNotFoundException("ID tác giả phải lớn hơn 0.");
        }

        private static void ValidateAuthor(Author data)
        {
            if (data is null)
                throw new Exception("Dữ liệu tác giả không được null.");

            if (string.IsNullOrWhiteSpace(data.AuthorName))
                throw new CatalogValidationException(nameof(Author.AuthorName), "Tên tác giả không được để trống.");

            string authorName = data.AuthorName.Trim();
            if (authorName.Length > 200)
                throw new CatalogValidationException(nameof(Author.AuthorName), "Tên tác giả không được vượt quá 200 ký tự.");

            if (data.BirthDate.HasValue && data.DeathDate.HasValue
                && data.DeathDate.Value < data.BirthDate.Value)
                throw new CatalogValidationException(nameof(Author.DeathDate), "Ngày mất không được trước ngày sinh.");

            data.AuthorName = authorName;
        }
    }
}
