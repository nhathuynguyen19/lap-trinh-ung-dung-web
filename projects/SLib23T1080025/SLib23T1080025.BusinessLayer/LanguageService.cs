using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class LanguageService(ILanguageRepository repository)
{
    public Task<IEnumerable<Language>> ListAsync() => repository.ListAsync();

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

        if (await repository.InUsedAsync(id))
        {
            throw new InvalidOperationException("Không thể xóa dữ liệu đang được sử dụng.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(Language data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.LanguageName))
        {
            throw new ArgumentException("Tên không được để trống.");
        }

        data.LanguageName = data.LanguageName.Trim();
        data.LanguageCode = data.LanguageCode?.Trim() ?? string.Empty;
        data.LanguageName = data.LanguageName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(data.LanguageCode))
        {
            throw new ArgumentException("Mã hoặc tên không được trống.");
        }

        if ((await repository.ListAsync()).Any(x =>
            x.LanguageId != data.LanguageId && x.LanguageCode == data.LanguageCode))
        {
            throw new ArgumentException("Mã hoặc tên đã tồn tại.");
        }

        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
