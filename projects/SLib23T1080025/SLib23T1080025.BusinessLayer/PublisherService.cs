using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class PublisherService(IPublisherRepository repository)
{
    public Task<IEnumerable<Publisher>> ListAsync() => repository.ListAsync();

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

        if (await repository.InUsedAsync(id))
        {
            throw new InvalidOperationException("Không thể xóa dữ liệu đang được sử dụng.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(Publisher data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.PublisherName))
        {
            throw new ArgumentException("Tên không được để trống.");
        }

        data.PublisherName = data.PublisherName.Trim();
        data.PublisherName = data.PublisherName?.Trim() ?? string.Empty;
        data.Address = data.Address?.Trim();
        data.Phone = data.Phone?.Trim();
        data.Email = data.Email?.Trim();
        data.Website = data.Website?.Trim();

        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
