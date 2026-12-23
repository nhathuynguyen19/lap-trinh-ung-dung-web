using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace SLib23T1080025.WebApp.Services;

/// <summary>
/// Lưu ảnh bìa tải lên vào wwwroot/uploads/covers.
/// Tên file luôn do hệ thống sinh (GUID + đuôi suy ra từ nội dung thật),
/// không dùng tên file gốc nên an toàn trên Windows (ký tự cấm, đường dẫn dài,
/// trùng tên, path traversal). Đường dẫn lưu vào CSDL dùng dấu "/" để
/// hiển thị được như URL trên mọi hệ điều hành.
/// </summary>
public sealed class BookCoverStorage
{
    public const long MaxBytes = 5 * 1024 * 1024;
    public const string RelativeFolder = "uploads/covers";

    private readonly string _folderPath;

    public BookCoverStorage(IWebHostEnvironment environment)
    {
        var webRoot = environment.WebRootPath
            ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        _folderPath = Path.Combine(webRoot, "uploads", "covers");
    }

    /// <summary>Kiểm tra file; trả về thông báo lỗi tiếng Việt hoặc null nếu hợp lệ.</summary>
    public async Task<string?> ValidateAsync(IFormFile? file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            return null;
        if (file.Length > MaxBytes)
            return "Ảnh bìa tối đa 5 MB. Vui lòng chọn ảnh nhỏ hơn.";

        var extension = await DetectExtensionAsync(file, cancellationToken);
        return extension is null
            ? "Ảnh bìa phải là file JPG, PNG, WebP hoặc GIF thật."
            : null;
    }

    /// <summary>Lưu file và trả về đường dẫn tương đối dạng uploads/covers/&lt;guid&gt;.jpg.</summary>
    public async Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var extension = await DetectExtensionAsync(file, cancellationToken)
            ?? throw new InvalidOperationException("Ảnh bìa không đúng định dạng JPG, PNG, WebP hoặc GIF.");

        Directory.CreateDirectory(_folderPath);
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var fullPath = Path.Combine(_folderPath, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return RelativeFolder + "/" + fileName;
    }

    /// <summary>
    /// Xóa ảnh bìa cục bộ do hệ thống tải lên. URL từ xa (http/https) và
    /// đường dẫn ngoài uploads/covers không bao giờ bị xóa.
    /// </summary>
    public void DeleteLocal(string? coverImagePath)
    {
        if (string.IsNullOrWhiteSpace(coverImagePath))
            return;

        var normalized = coverImagePath.Trim().Replace('\\', '/').TrimStart('~', '/');
        if (!normalized.StartsWith(RelativeFolder + "/", StringComparison.OrdinalIgnoreCase))
            return;

        var fileName = Path.GetFileName(normalized);
        if (string.IsNullOrWhiteSpace(fileName) || fileName != normalized[(RelativeFolder.Length + 1)..])
            return;

        var fullPath = Path.Combine(_folderPath, fileName);
        try
        {
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
        catch (IOException)
        {
            // File đang bị khóa (ví dụ Windows còn giữ handle): bỏ qua,
            // bản ghi CSDL đã trỏ sang ảnh mới nên không ảnh hưởng sử dụng.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    /// <summary>Nhận diện định dạng theo magic bytes, không tin đuôi file/Content-Type.</summary>
    private static async Task<string?> DetectExtensionAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var header = new byte[12];
        int read;
        await using (var stream = file.OpenReadStream())
        {
            read = await stream.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
        }

        if (read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            return ".jpg";
        if (read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
            && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
            return ".png";
        if (read >= 6 && header[0] == (byte)'G' && header[1] == (byte)'I' && header[2] == (byte)'F'
            && header[3] == (byte)'8' && (header[4] == (byte)'7' || header[4] == (byte)'9') && header[5] == (byte)'a')
            return ".gif";
        if (read >= 12 && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F'
            && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P')
            return ".webp";
        return null;
    }
}
