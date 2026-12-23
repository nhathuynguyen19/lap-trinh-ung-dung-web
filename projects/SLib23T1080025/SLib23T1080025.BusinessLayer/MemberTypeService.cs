using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class MemberTypeService(IMemberTypeRepository repository)
{
    public Task<IEnumerable<MemberType>> ListAsync() => repository.ListAsync();
    public Task<IEnumerable<MemberTypeDTO>> SearchAsync(string? search, string? sort) =>
        repository.SearchAsync(search?.Trim(), CatalogText.NormalizeSort(sort));
    public async Task<int> UsageCountAsync(int id) { await GetAsync(id); return await repository.UsageCountAsync(id); }
    public async Task<int> SecondaryUsageCountAsync(int id) { await GetAsync(id); return await repository.SecondaryUsageCountAsync(id); }

    public async Task<MemberType> GetAsync(int id) =>
        id > 0
            ? await repository.GetAsync(id) ?? throw new KeyNotFoundException("Không tìm thấy dữ liệu.")
            : throw new KeyNotFoundException("ID không hợp lệ.");

    public async Task<bool> InUsedAsync(int id)
    {
        await GetAsync(id);
        return await repository.InUsedAsync(id);
    }

    public async Task<int> AddAsync(MemberType data)
    {
        await ValidateAsync(data);
        return await repository.AddAsync(data);
    }

    public async Task<bool> UpdateAsync(MemberType data)
    {
        await GetAsync(data.MemberTypeId);
        await ValidateAsync(data);
        return await repository.UpdateAsync(data);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await GetAsync(id);

        var usage = await repository.UsageCountAsync(id);
        if (usage > 0)
        {
            throw new CatalogValidationException(nameof(MemberType.TypeName),
                $"Không thể xóa loại độc giả đang được {usage} độc giả sử dụng. Hãy chuyển các mục liên quan sang danh mục khác hoặc ngừng hoạt động thay vì xóa.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(MemberType data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.TypeName))
        {
            throw new CatalogValidationException(nameof(MemberType.TypeName), "Tên loại độc giả không được để trống.");
        }

        data.TypeName = data.TypeName.Trim();
        data.TypeName = data.TypeName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(data.TypeName))
        {
            throw new CatalogValidationException(nameof(MemberType.TypeName), "Tên loại độc giả không được để trống.");
        }

        if ((await repository.ListAsync()).Any(x => x.MemberTypeId != data.MemberTypeId && CatalogText.Same(x.TypeName, data.TypeName)))
            throw new CatalogValidationException(nameof(MemberType.TypeName), "Tên loại độc giả đã tồn tại. Hãy chọn bản ghi hiện có hoặc đổi tên phân biệt.");

        if (data.MaxActiveLoans < 0)
            throw new CatalogValidationException(nameof(MemberType.MaxActiveLoans), "Số sách mượn tối đa không được âm.");
        if (data.LoanPeriodDays <= 0)
            throw new CatalogValidationException(nameof(MemberType.LoanPeriodDays), "Thời hạn mượn phải lớn hơn 0 ngày.");
        if (data.MaxRenewals < 0)
            throw new CatalogValidationException(nameof(MemberType.MaxRenewals), "Số lần gia hạn tối đa không được âm.");

        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
