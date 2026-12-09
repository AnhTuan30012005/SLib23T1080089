using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu cho bảng Authors (Tác giả).
    /// Kế thừa toàn bộ các phép xử lý dữ liệu chung từ ICommonRepository.
    /// </summary>
    public interface IAuthorRepository : ICommonRepository<Author>
    {
    }

    /// <summary>
    /// Giao diện tương thích cho tên gọi số nhiều IAuthorsRepository.
    /// </summary>
    public interface IAuthorsRepository : IAuthorRepository
    {
    }
}
