namespace SLib23T1080025.WebApp.Controllers;

/// <summary>
/// Ánh xạ ngoại lệ nghiệp vụ thành thông báo thân thiện; lỗi hệ thống/CSDL
/// không lộ chi tiết kỹ thuật (SQL, tên bảng...) ra giao diện.
/// </summary>
public static class FriendlyError
{
    public static string Message(Exception ex) => ex switch
    {
        ArgumentException or KeyNotFoundException or InvalidOperationException => ex.Message,
        _ => "Đã xảy ra lỗi hệ thống. Vui lòng thử lại; nếu vẫn lỗi, hãy liên hệ quản trị viên."
    };
}
