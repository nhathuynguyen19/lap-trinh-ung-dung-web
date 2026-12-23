using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class CategoryService(ICategoryRepository repository)
{
    public Task<IEnumerable<Category>> ListAsync() => repository.ListAsync();
    public Task<IEnumerable<CategoryDTO>> SearchAsync(string? search, string? sort) =>
        repository.SearchAsync(search?.Trim(), CatalogText.NormalizeSort(sort));
    public async Task<int> UsageCountAsync(int id) { await GetAsync(id); return await repository.UsageCountAsync(id); }
    public async Task<int> SecondaryUsageCountAsync(int id) { await GetAsync(id); return await repository.SecondaryUsageCountAsync(id); }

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

        var usage = await repository.UsageCountAsync(id);
        var children = await repository.SecondaryUsageCountAsync(id);
        if (usage > 0 || children > 0)
        {
            throw new CatalogValidationException(nameof(Category.CategoryName),
                $"Không thể xóa thể loại đang có {usage} đầu sách và {children} thể loại con. Hãy chuyển sách/thể loại con sang mục khác hoặc ngừng hoạt động thay vì xóa.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(Category data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.CategoryName))
        {
            throw new CatalogValidationException(nameof(Category.CategoryName), "Tên thể loại không được để trống.");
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
                throw new CatalogValidationException(nameof(Category.ParentCategoryId), "Thể loại cha tạo vòng lặp. Hãy chọn thể loại cha khác.");
            }

            var item = await repository.GetAsync(parent.Value)
                ?? throw new CatalogValidationException(nameof(Category.ParentCategoryId), "Thể loại cha không tồn tại.");
            parent = item.ParentCategoryId;
        }

        if ((await repository.ListAsync()).Any(x => x.CategoryId != data.CategoryId
                && x.ParentCategoryId == data.ParentCategoryId
                && CatalogText.Same(x.CategoryName, data.CategoryName)))
            throw new CatalogValidationException(nameof(Category.CategoryName), "Tên thể loại đã tồn tại trong cùng thể loại cha. Hãy đổi tên hoặc chọn thể loại cha khác.");
        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
