using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class MemberTypeService(IMemberTypeRepository repository)
{
    public Task<IEnumerable<MemberType>> ListAsync() => repository.ListAsync();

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

        if (await repository.InUsedAsync(id))
        {
            throw new InvalidOperationException("Không thể xóa dữ liệu đang được sử dụng.");
        }

        return await repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(MemberType data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.TypeName))
        {
            throw new ArgumentException("Tên không được để trống.");
        }

        data.TypeName = data.TypeName.Trim();
        data.TypeName = data.TypeName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(data.TypeName))
        {
            throw new ArgumentException("Mã hoặc tên không được trống.");
        }

        if ((await repository.ListAsync()).Any(x =>
            x.MemberTypeId != data.MemberTypeId && x.TypeName == data.TypeName))
        {
            throw new ArgumentException("Mã hoặc tên đã tồn tại.");
        }

        if (data.MaxActiveLoans < 0 || data.MaxRenewals < 0 || data.LoanPeriodDays <= 0)
        {
            throw new ArgumentException("Chính sách mượn không hợp lệ.");
        }

        System.ComponentModel.DataAnnotations.Validator.ValidateObject(
            data,
            new System.ComponentModel.DataAnnotations.ValidationContext(data),
            true);
        await Task.CompletedTask;
    }
}
