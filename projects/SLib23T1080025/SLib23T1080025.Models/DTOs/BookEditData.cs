using System.Collections.Generic;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// Toàn bộ dữ liệu màn hình cập nhật đầu sách: bản thân đầu sách,
    /// 2 danh sách tác giả (đã gán / chưa gán), 2 danh sách phân loại
    /// (đã gán / chưa gán) và danh sách nhà xuất bản, ngôn ngữ đổ combobox.
    /// </summary>
    public class BookEditData
    {
        public Book Book { get; set; } = null!;

        public List<Author> AssignedAuthors { get; set; } = new List<Author>();

        public List<Author> AvailableAuthors { get; set; } = new List<Author>();

        public List<Category> AssignedCategories { get; set; } = new List<Category>();

        public List<Category> AvailableCategories { get; set; } = new List<Category>();

        public List<Publisher> Publishers { get; set; } = new List<Publisher>();

        public List<Language> Languages { get; set; } = new List<Language>();
    }
}
