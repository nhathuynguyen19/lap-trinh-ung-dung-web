using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class LanguageService(ILanguageRepository repository)
{
    public Task<IEnumerable<Language>> ListAsync() => repository.ListAsync();
    public Task<IEnumerable<LanguageDTO>> SearchAsync(string? search, string? sort) =>
        repository.SearchAsync(search?.Trim(), CatalogText.NormalizeSort(sort));
    public async Task<int> UsageCountAsync(int id) { await GetAsync(id); return await repository.UsageCountAsync(id); }
    public async Task<int> SecondaryUsageCountAsync(int id) { await GetAsync(id); return await repository.SecondaryUsageCountAsync(id); }

    public async Task<Language> GetAsync(int id) =>
        id > 0
            ? await repository.GetAsync(id) ?? throw new KeyNotFoundException("Không tìm thấy dữ liệu.")
            : throw new KeyNotFoundException("ID không hợp lệ.");

    public async Task<bool> InUsedAsync(int id)
    {
        await GetAsync(id);
        return await repository.InUsedAsync(id);
    }

    public async Task<int> AddAsync(Language data)
    {
        await ValidateAsync(data);
        return await repository.AddAsync(data);
    }

    public async Task<bool> UpdateAsync(Language data)
    {
        await GetAsync(data.LanguageId);
        await ValidateAsync(data);
        return await repository.UpdateAsync(data);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await GetAsync(id);

        var usage = await repository.UsageCountAsync(id);
        if (usage > 0)
        {
            throw new CatalogValidationException(nameof(Language.LanguageName),
                $"Không thể xóa ngôn ngữ đang được {usage} đầu sách sử dụng. Hãy chuyển các mục liên quan sang danh mục khác hoặc ngừng hoạt động thay vì xóa.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(Language data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.LanguageName))
        {
            throw new CatalogValidationException(nameof(Language.LanguageName), "Tên ngôn ngữ không được để trống.");
        }

        data.LanguageName = data.LanguageName.Trim();
        data.LanguageCode = data.LanguageCode?.Trim().ToLowerInvariant() ?? string.Empty;
        data.LanguageName = data.LanguageName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(data.LanguageCode))
        {
            throw new CatalogValidationException(nameof(Language.LanguageCode), "Mã ngôn ngữ không được để trống.");
        }

        var existing = (await repository.ListAsync()).Where(x => x.LanguageId != data.LanguageId).ToList();
        if (existing.Any(x => CatalogText.Same(x.LanguageCode, data.LanguageCode)))
            throw new CatalogValidationException(nameof(Language.LanguageCode), $"Mã ngôn ngữ '{data.LanguageCode}' đã tồn tại. Hãy dùng mã khác.");
        if (existing.Any(x => CatalogText.Same(x.LanguageName, data.LanguageName)))
            throw new CatalogValidationException(nameof(Language.LanguageName), "Tên ngôn ngữ đã tồn tại. Hãy chọn bản ghi hiện có hoặc đổi tên phân biệt.");

        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
