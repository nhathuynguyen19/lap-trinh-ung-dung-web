using System;
using System.Collections.Generic;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.BusinessLayer;

public class MemberService(IMemberRepository repository)
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    private static readonly HashSet<string> AcceptedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Active", "Suspended", "Expired", "Closed"
    };

    private static readonly HashSet<string> AcceptedGenders = new(StringComparer.Ordinal)
    {
        "Male", "Female", "Other"
    };

    /// <summary>
    /// Tìm/lọc thành viên theo tên (contains), loại thành viên và trạng thái, có phân trang.
    /// Trang được chuẩn hóa (page &gt;= 1, pageSize mặc định 20, tối đa 100).
    /// Bộ lọc trạng thái không hợp lệ ném ArgumentException (đã chọn phương án validate nghiêm ngặt, dokumentasikan).
    /// </summary>
    public Task<MemberSearchResult> SearchAsync(string? name, int? memberTypeId, string? status, int page, int pageSize)
    {
        name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();

        if (memberTypeId.HasValue && memberTypeId.Value <= 0)
        {
            throw new ArgumentException("Loại thành viên phải lớn hơn 0.", nameof(memberTypeId));
        }

        status = NormalizeStatus(status);

        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? DefaultPageSize : (pageSize > MaxPageSize ? MaxPageSize : pageSize);

        return repository.SearchAsync(name, memberTypeId, status, page, pageSize);
    }

    /// <summary>
    /// Lấy chi tiết thành viên theo id. Ném KeyNotFoundException nếu không tìm thấy.
    /// </summary>
    public async Task<MemberDTO> GetAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID thành viên không hợp lệ.", nameof(id));
        }

        return await repository.GetAsync(id) ?? throw new KeyNotFoundException("Không tìm thấy thành viên.");
    }

    /// <summary>
    /// Hồ sơ chi tiết kèm sách đang mượn, lịch sử, quá hạn và tiền phạt.
    /// </summary>
    public async Task<MemberDetailsDTO> GetDetailsAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID thành viên không hợp lệ.", nameof(id));
        }

        return await repository.GetDetailsAsync(id)
            ?? throw new KeyNotFoundException("Không tìm thấy thành viên.");
    }

    /// <summary>
    /// Thêm mới thành viên. Gán MemberStatus = Active, ExpiredAt = null; RegisteredAt để database mặc định (LOCALTIMESTAMP).
    /// Trùng Mã thành viên bị ràng buộc UNIQUE của database ném lỗi (không bắt trong service).
    /// Không inject MemberTypeService; ràng buộc FK MemberTypeId được database guardian.
    /// </summary>
    public async Task<int> AddAsync(Member data)
    {
        ValidateProfile(data);

        data.MemberStatus = "Active";
        data.ExpiredAt = null;

        return await repository.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật chỉ trường hồ sơ. Lấy trước để bảo đảm bản ghi tồn tại; không tin cậy trạng thái/hết hạn/đăng ký từ đầu vào
    /// (repository chỉ cập nhật trường hồ sơ, bỏ qua trạng thái/hết hạn/đăng ký).
    /// </summary>
    public async Task<bool> UpdateProfileAsync(Member data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        await GetAsync(data.MemberId); // đảm bảo tồn tại, bảo giữ invariant

        ValidateProfile(data);

        return await repository.UpdateProfileAsync(data);
    }

    /// <summary>
    /// Khóa thẻ thành viên (Suspended). Các trường khác giữ nguyên.
    /// </summary>
    public async Task LockAsync(int id)
    {
        var member = await GetAsync(id);
        if (!string.Equals(member.MemberStatus, "Active", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Chỉ có thể khóa thẻ đang hoạt động.");
        }

        await UpdateStatus(id, "Suspended");
    }

    /// <summary>
    /// Mở khóa: nếu ExpiredAt null hoặc &gt;= hôm nay => Active; nếu đã qua hạn => Expired.
    /// Dùng DateOnly.FromDateTime(DateTime.Today) theo ngày địa phương của ứng dụng.
    /// </summary>
    public async Task UnlockAsync(int id)
    {
        var member = await GetAsync(id);
        if (!string.Equals(member.MemberStatus, "Suspended", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Thẻ độc giả hiện không bị khóa.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var newStatus = (member.ExpiredAt == null || member.ExpiredAt >= today)
            ? "Active"
            : "Expired";

        await UpdateStatus(id, newStatus);
    }

    /// <summary>
    /// Gia hạn thẻ +12 tháng vào ngày muộn hơn giữa ExpiredAt và hôm nay.
    /// Thẻ Closed ném InvalidOperationException. Nếu hạn cũ null thì dùng hôm nay làm mốc.
    /// Nếu trạng thái hiện tại Expired => mới thành Active; nếu Suspended => giữ Suspended; các trạng thái khác => giữ nguyên.
    /// Trả về DTO đã làm mới.
    /// </summary>
    public async Task<MemberDTO> RenewCardAsync(int id)
    {
        var member = await GetAsync(id);

        if (string.Equals(member.MemberStatus, "Closed", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Thẻ đã đóng không thể gia hạn.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var baseDate = (member.ExpiredAt.HasValue && member.ExpiredAt.Value > today)
            ? member.ExpiredAt.Value
            : today;
        var newExpiry = baseDate.AddMonths(12);

        var newStatus = string.Equals(member.MemberStatus, "Expired", StringComparison.OrdinalIgnoreCase)
            ? "Active"
            : member.MemberStatus;

        await repository.UpdateExpiryAndStatusAsync(id, newExpiry, newStatus);

        return await GetAsync(id);
    }

    /// <summary>
    /// Xóa cứng. Nếu thành viên đang được tham chiếu từ Loans thì ném InvalidOperationException thân thiện,
    /// không thực hiện xóa (FK cũng sẽ chặn ở database). Không sửa schema, không chạy SQL thủ công.
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        await GetAsync(id); // đảm bảo tồn tại

        if (await repository.IsUsedAsync(id))
        {
            throw new InvalidOperationException("Không thể xóa thành viên đang có phiếu mượn tham chiếu.");
        }

        return await repository.DeleteAsync(id);
    }

    private Task UpdateStatus(int id, string status)
    {
        return repository.UpdateStatusAsync(id, status);
    }

    private static string? NormalizeStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        var s = status.Trim();
        foreach (var accepted in AcceptedStatuses)
        {
            if (string.Equals(s, accepted, StringComparison.OrdinalIgnoreCase))
            {
                return accepted;
            }
        }

        throw new ArgumentException(
            $"Trạng thái không hợp lệ: '{s}'. Các giá trị chấp nhận: {string.Join(", ", AcceptedStatuses)}.",
            nameof(status));
    }

    private static void ValidateProfile(Member data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(data.MemberCode))
        {
            throw new ArgumentException("Mã thành viên không được để trống.", nameof(data.MemberCode));
        }
        data.MemberCode = data.MemberCode.Trim();
        if (data.MemberCode.Length > 30)
        {
            throw new ArgumentException("Mã thành viên không quá 30 ký tự.", nameof(data.MemberCode));
        }

        if (string.IsNullOrWhiteSpace(data.FullName))
        {
            throw new ArgumentException("Họ và tên không được để trống.", nameof(data.FullName));
        }
        data.FullName = data.FullName.Trim();
        if (data.FullName.Length > 200)
        {
            throw new ArgumentException("Họ và tên không quá 200 ký tự.", nameof(data.FullName));
        }

        if (!string.IsNullOrWhiteSpace(data.Gender) && !AcceptedGenders.Contains(data.Gender))
        {
            throw new ArgumentException("Giới tính phải là Male, Female, Other hoặc trống.", nameof(data.Gender));
        }

        if (data.Email is not null && data.Email.Length > 254)
        {
            throw new ArgumentException("Email không quá 254 ký tự.", nameof(data.Email));
        }
        if (data.Phone is not null && data.Phone.Length > 20)
        {
            throw new ArgumentException("Số điện thoại không quá 20 ký tự.", nameof(data.Phone));
        }
        if (data.Address is not null && data.Address.Length > 300)
        {
            throw new ArgumentException("Địa chỉ không quá 300 ký tự.", nameof(data.Address));
        }
        if (data.Organization is not null && data.Organization.Length > 200)
        {
            throw new ArgumentException("Cơ quan không quá 200 ký tự.", nameof(data.Organization));
        }
        if (data.Notes is not null && data.Notes.Length > 500)
        {
            throw new ArgumentException("Ghi chú không quá 500 ký tự.", nameof(data.Notes));
        }

        if (data.DateOfBirth.HasValue && data.DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException("Ngày sinh không được trong tương lai.", nameof(data.DateOfBirth));
        }
    }
}
