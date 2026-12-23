using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class LocationService(ILocationRepository repository)
{
    public Task<IEnumerable<Location>> ListAsync() => repository.ListAsync();
    public Task<IEnumerable<LocationDTO>> SearchAsync(string? search, string? sort) =>
        repository.SearchAsync(search?.Trim(), CatalogText.NormalizeSort(sort));
    public async Task<int> UsageCountAsync(int id) { await GetAsync(id); return await repository.UsageCountAsync(id); }
    public async Task<int> SecondaryUsageCountAsync(int id) { await GetAsync(id); return await repository.SecondaryUsageCountAsync(id); }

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

        var usage = await repository.UsageCountAsync(id);
        if (usage > 0)
        {
            throw new CatalogValidationException(nameof(Location.LocationName),
                $"Không thể xóa vị trí lưu trữ đang được {usage} bản sao sách sử dụng. Hãy chuyển các mục liên quan sang danh mục khác hoặc ngừng hoạt động thay vì xóa.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(Location data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.LocationName))
        {
            throw new CatalogValidationException(nameof(Location.LocationName), "Tên vị trí lưu trữ không được để trống.");
        }

        data.LocationName = data.LocationName.Trim();
        data.LocationCode = data.LocationCode?.Trim().ToUpperInvariant() ?? string.Empty;
        data.LocationName = data.LocationName?.Trim() ?? string.Empty;
        data.Floor = data.Floor?.Trim();
        data.Room = data.Room?.Trim();
        data.Shelf = data.Shelf?.Trim();
        data.Description = data.Description?.Trim();
        if (string.IsNullOrWhiteSpace(data.LocationCode))
        {
            throw new CatalogValidationException(nameof(Location.LocationCode), "Mã vị trí không được để trống.");
        }

        var existing = (await repository.ListAsync()).Where(x => x.LocationId != data.LocationId).ToList();
        if (existing.Any(x => CatalogText.Same(x.LocationCode, data.LocationCode)))
            throw new CatalogValidationException(nameof(Location.LocationCode), $"Mã vị trí '{data.LocationCode}' đã tồn tại. Hãy dùng mã khác.");
        if (existing.Any(x => CatalogText.Same(x.LocationName, data.LocationName)))
            throw new CatalogValidationException(nameof(Location.LocationName), "Tên vị trí lưu trữ đã tồn tại. Hãy đổi tên phân biệt theo phòng/kệ.");

        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
