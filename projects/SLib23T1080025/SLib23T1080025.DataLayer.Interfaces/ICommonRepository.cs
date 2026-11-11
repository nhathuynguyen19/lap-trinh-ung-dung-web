using System.Collections.Generic;
using System.Threading.Tasks;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện generic định nghĩa các hợp đồng truy xuất và thao tác dữ liệu cơ bản cho các thực thể.
    /// </summary>
    /// <typeparam name="TEntity">Kiểu thực thể dữ liệu (Class entity), phải là một class.</typeparam>
    public interface ICommonRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// Lấy toàn bộ danh sách bản ghi của thực thể.
        /// </summary>
        /// <returns>Tập hợp các bản ghi kiểu <typeparamref name="TEntity"/>.</returns>
        Task<IEnumerable<TEntity>> ListAsync();

        /// <summary>
        /// Lấy thông tin một bản ghi cụ thể dựa vào khóa chính.
        /// </summary>
        /// <param name="id">Khóa chính của bản ghi cần lấy.</param>
        /// <returns>Đối tượng thực thể nếu tìm thấy; ngược lại trả về null.</returns>
        Task<TEntity?> GetAsync(int id);

        /// <summary>
        /// Bổ sung một bản ghi mới vào cơ sở dữ liệu.
        /// </summary>
        /// <param name="data">Dữ liệu thực thể cần thêm mới.</param>
        /// <returns>Khóa chính vừa được sinh tự động của bản ghi mới.</returns>
        Task<int> AddAsync(TEntity data);

        /// <summary>
        /// Cập nhật thông tin của một bản ghi đã tồn tại.
        /// </summary>
        /// <param name="data">Dữ liệu thực thể đã chỉnh sửa.</param>
        /// <returns>True nếu cập nhật thành công ít nhất một bản ghi; ngược lại False.</returns>
        Task<bool> UpdateAsync(TEntity data);

        /// <summary>
        /// Xóa một bản ghi khỏi cơ sở dữ liệu dựa vào khóa chính.
        /// </summary>
        /// <param name="id">Khóa chính của bản ghi cần xóa.</param>
        /// <returns>True nếu xóa thành công; ngược lại False.</returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Kiểm tra xem bản ghi hiện tại có đang được tham chiếu làm khóa ngoại ở các bảng khác hoặc bởi bản ghi khác trong cùng bảng hay không.
        /// </summary>
        /// <param name="id">Khóa chính của bản ghi cần kiểm tra.</param>
        /// <returns>True nếu bản ghi đang được tham chiếu bởi khóa ngoại; ngược lại False.</returns>
        Task<bool> InUsedAsync(int id);
    }
}
