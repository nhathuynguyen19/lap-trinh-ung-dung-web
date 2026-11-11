using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class LocationService(ILocationRepository repository)
{
    public Task<IEnumerable<Location>> ListAsync() => repository.ListAsync();

    public async Task<Location> GetAsync(int id) =>
        id > 0
            ? await repository.GetAsync(id) ?? throw new KeyNotFoundException("Không tìm thấy dữ liệu.")
            : throw new KeyNotFoundException("ID không hợp lệ.");

    public async Task<bool> InUsedAsync(int id)
    {
        await GetAsync(id);
        return await repository.InUsedAsync(id);
    }

    public async Task<int> AddAsync(Location data)
    {
        await ValidateAsync(data);
        return await repository.AddAsync(data);
    }

    public async Task<bool> UpdateAsync(Location data)
    {
        await GetAsync(data.LocationId);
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

    private async Task ValidateAsync(Location data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.LocationName))
        {
            throw new ArgumentException("Tên không được để trống.");
        }

        data.LocationName = data.LocationName.Trim();
        data.LocationCode = data.LocationCode?.Trim() ?? string.Empty;
        data.LocationName = data.LocationName?.Trim() ?? string.Empty;
        data.Floor = data.Floor?.Trim();
        data.Room = data.Room?.Trim();
        data.Shelf = data.Shelf?.Trim();
        data.Description = data.Description?.Trim();
        if (string.IsNullOrWhiteSpace(data.LocationCode))
        {
            throw new ArgumentException("Mã hoặc tên không được trống.");
        }

        if ((await repository.ListAsync()).Any(x =>
            x.LocationId != data.LocationId && x.LocationCode == data.LocationCode))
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
