using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu cho bảng Authors (Tác giả).
    /// Kế thừa IAuthorRepository và toàn bộ các phép xử lý dữ liệu chung từ ICommonRepository.
    /// </summary>
    public interface IAuthorDAL : IAuthorRepository
    {
    }
}
