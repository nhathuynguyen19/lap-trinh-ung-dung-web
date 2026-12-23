using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class PublisherService(IPublisherRepository repository)
{
    public Task<IEnumerable<Publisher>> ListAsync() => repository.ListAsync();
    public Task<IEnumerable<PublisherDTO>> SearchAsync(string? search, string? sort) =>
        repository.SearchAsync(search?.Trim(), CatalogText.NormalizeSort(sort));
    public async Task<int> UsageCountAsync(int id) { await GetAsync(id); return await repository.UsageCountAsync(id); }
    public async Task<int> SecondaryUsageCountAsync(int id) { await GetAsync(id); return await repository.SecondaryUsageCountAsync(id); }

    public async Task<Publisher> GetAsync(int id) =>
        id > 0
            ? await repository.GetAsync(id) ?? throw new KeyNotFoundException("Không tìm thấy dữ liệu.")
            : throw new KeyNotFoundException("ID không hợp lệ.");

    public async Task<bool> InUsedAsync(int id)
    {
        await GetAsync(id);
        return await repository.InUsedAsync(id);
    }

    public async Task<int> AddAsync(Publisher data)
    {
        await ValidateAsync(data);
        return await repository.AddAsync(data);
    }

    public async Task<bool> UpdateAsync(Publisher data)
    {
        await GetAsync(data.PublisherId);
        await ValidateAsync(data);
        return await repository.UpdateAsync(data);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await GetAsync(id);

        var usage = await repository.UsageCountAsync(id);
        if (usage > 0)
        {
            throw new CatalogValidationException(nameof(Publisher.PublisherName),
                $"Không thể xóa nhà xuất bản đang được {usage} đầu sách sử dụng. Hãy chuyển các mục liên quan sang danh mục khác hoặc ngừng hoạt động thay vì xóa.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(Publisher data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.PublisherName))
        {
            throw new CatalogValidationException(nameof(Publisher.PublisherName), "Tên nhà xuất bản không được để trống.");
        }

        data.PublisherName = data.PublisherName.Trim();
        data.PublisherName = data.PublisherName?.Trim() ?? string.Empty;
        data.Address = data.Address?.Trim();
        data.Phone = data.Phone?.Trim();
        data.Email = data.Email?.Trim();
        data.Website = data.Website?.Trim();

        var existing = (await repository.ListAsync()).Where(x => x.PublisherId != data.PublisherId).ToList();
        if (existing.Any(x => CatalogText.Same(x.PublisherName, data.PublisherName)))
            throw new CatalogValidationException(nameof(Publisher.PublisherName), "Tên nhà xuất bản đã tồn tại. Hãy chọn bản ghi hiện có hoặc đổi tên phân biệt.");
        if (!string.IsNullOrWhiteSpace(data.Email) && existing.Any(x => CatalogText.Same(x.Email, data.Email)))
            throw new CatalogValidationException(nameof(Publisher.Email), "Email nhà xuất bản đã được dùng cho một nhà xuất bản khác.");
        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
