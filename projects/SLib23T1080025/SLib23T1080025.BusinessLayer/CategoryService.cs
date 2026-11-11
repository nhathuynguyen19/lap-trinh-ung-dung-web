using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class CategoryService(ICategoryRepository repository)
{
    public Task<IEnumerable<Category>> ListAsync() => repository.ListAsync();

    public async Task<Category> GetAsync(int id) =>
        id > 0
            ? await repository.GetAsync(id) ?? throw new KeyNotFoundException("Không tìm thấy dữ liệu.")
            : throw new KeyNotFoundException("ID không hợp lệ.");

    public async Task<bool> InUsedAsync(int id)
    {
        await GetAsync(id);
        return await repository.InUsedAsync(id);
    }

    public async Task<int> AddAsync(Category data)
    {
        await ValidateAsync(data);
        return await repository.AddAsync(data);
    }

    public async Task<bool> UpdateAsync(Category data)
    {
        await GetAsync(data.CategoryId);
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

    private async Task ValidateAsync(Category data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.CategoryName))
        {
            throw new ArgumentException("Tên không được để trống.");
        }

        data.CategoryName = data.CategoryName.Trim();
        data.CategoryName = data.CategoryName?.Trim() ?? string.Empty;
        data.Description = data.Description?.Trim();
        var visited = new HashSet<int>();
        if (data.CategoryId > 0)
        {
            visited.Add(data.CategoryId);
        }

        var parent = data.ParentCategoryId;

        while (parent.HasValue)
        {
            if (!visited.Add(parent.Value))
            {
                throw new ArgumentException("Thể loại cha tạo vòng lặp.");
            }

            var item = await repository.GetAsync(parent.Value)
                ?? throw new ArgumentException("Thể loại cha không tồn tại.");
            parent = item.ParentCategoryId;
        }

        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
