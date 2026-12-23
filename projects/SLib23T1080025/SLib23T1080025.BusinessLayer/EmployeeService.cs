using System.Net.Mail;
using System.Security.Cryptography;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;
namespace SLib23T1080025.BusinessLayer;
public class EmployeeService(IEmployeeRepository repository)
{
    private const int PasswordIterations = 100_000;
    public Task<EmployeeSearchResult> SearchAsync(string? keyword, bool? isWorking, int page, int pageSize) =>
        repository.SearchAsync(string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(), isWorking,
            Math.Max(1, page), pageSize < 1 ? 20 : Math.Min(pageSize, 100));
    public async Task<EmployeeDTO> GetAsync(int id)
    {
        if (id <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.", nameof(id));
        return await repository.GetAsync(id) ?? throw new KeyNotFoundException("Không tìm thấy nhân viên.");
    }
    public async Task<int> AddAsync(Employee data)
    {
        Validate(data);
        if (await repository.EmailExistsAsync(data.Email, null))
            throw new ArgumentException("Email này đã được dùng cho một nhân viên khác.", nameof(data.Email));
        data.Password = string.IsNullOrWhiteSpace(data.Password) ? null : HashPassword(data.Password);
        return await repository.AddAsync(data);
    }
    public async Task<bool> UpdateAsync(Employee data)
    {
        var existing = await GetAsync(data.EmployeeId);
        Validate(data);
        if (await repository.EmailExistsAsync(data.Email, data.EmployeeId))
            throw new ArgumentException("Email này đã được dùng cho một nhân viên khác.", nameof(data.Email));
        var updated = await repository.UpdateProfileAsync(data);
        if (updated && !string.IsNullOrWhiteSpace(data.Password))
            await repository.UpdatePasswordHashAsync(data.EmployeeId, HashPassword(data.Password));
        _ = existing;
        return updated;
    }
    public async Task SetWorkingAsync(int id, bool isWorking)
    {
        var employee = await GetAsync(id);
        if (employee.IsWorking == isWorking)
            throw new InvalidOperationException(isWorking ? "Nhân viên đang ở trạng thái làm việc." : "Nhân viên đã ngừng làm việc.");
        if (!await repository.SetWorkingAsync(id, isWorking))
            throw new KeyNotFoundException("Không tìm thấy nhân viên.");
    }
    public async Task DeleteAsync(int id)
    {
        await GetAsync(id);
        if (await repository.IsUsedAsync(id))
            throw new InvalidOperationException("Không thể xóa nhân viên đã xử lý phiếu mượn. Hãy chuyển sang trạng thái ngừng làm việc để giữ lịch sử.");
        if (!await repository.DeleteAsync(id)) throw new KeyNotFoundException("Không tìm thấy nhân viên.");
    }
    public async Task<EmployeeDTO?> AuthenticateAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password)) return null;
        var employee = await repository.GetByEmailAsync(email.Trim());
        if (employee is null || !employee.IsWorking || string.IsNullOrWhiteSpace(employee.Password)) return null;
        return VerifyPassword(password, employee.Password) ? employee : null;
    }
    public async Task ChangePasswordAsync(int id, string currentPassword, string newPassword)
    {
        var employee = await GetAsync(id);
        if (string.IsNullOrWhiteSpace(employee.Password) || !VerifyPassword(currentPassword, employee.Password))
            throw new ArgumentException("Mật khẩu hiện tại không đúng.", nameof(currentPassword));
        ValidatePassword(newPassword);
        if (VerifyPassword(newPassword, employee.Password))
            throw new ArgumentException("Mật khẩu mới phải khác mật khẩu hiện tại.", nameof(newPassword));
        await repository.UpdatePasswordHashAsync(id, HashPassword(newPassword));
    }
    public static string HashPassword(string password)
    {
        ValidatePassword(password);
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, PasswordIterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${PasswordIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
    public static bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || !int.TryParse(parts[1], out var iterations)) return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException) { return false; }
    }
    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            throw new ArgumentException("Mật khẩu phải có ít nhất 8 ký tự.", nameof(password));
        if (password.Length > 128) throw new ArgumentException("Mật khẩu không quá 128 ký tự.", nameof(password));
    }
    private static void Validate(Employee data)
    {
        ArgumentNullException.ThrowIfNull(data);
        data.FirstName = data.FirstName?.Trim() ?? string.Empty;
        data.LastName = data.LastName?.Trim() ?? string.Empty;
        data.Email = data.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        data.Phone = string.IsNullOrWhiteSpace(data.Phone) ? null : data.Phone.Trim();
        data.Address = string.IsNullOrWhiteSpace(data.Address) ? null : data.Address.Trim();
        if (data.FirstName.Length is 0 or > 50) throw new ArgumentException("Tên nhân viên bắt buộc và không quá 50 ký tự.", nameof(data.FirstName));
        if (data.LastName.Length is 0 or > 100) throw new ArgumentException("Họ và tên đệm bắt buộc và không quá 100 ký tự.", nameof(data.LastName));
        if (data.Email.Length is 0 or > 50 || !MailAddress.TryCreate(data.Email, out _))
            throw new ArgumentException("Email nhân viên chưa đúng định dạng hoặc dài quá 50 ký tự.", nameof(data.Email));
        if (data.Phone?.Length > 50) throw new ArgumentException("Số điện thoại không quá 50 ký tự.", nameof(data.Phone));
        if (data.Address?.Length > 255) throw new ArgumentException("Địa chỉ không quá 255 ký tự.", nameof(data.Address));
        if (data.DateOfBirth.HasValue && data.DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Ngày sinh không được ở tương lai.", nameof(data.DateOfBirth));
        if (!string.IsNullOrWhiteSpace(data.Password)) ValidatePassword(data.Password);
    }
}
