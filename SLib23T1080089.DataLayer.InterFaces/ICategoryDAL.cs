using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu cho bảng Categories (Thể loại / Chủ đề).
    /// Kế thừa toàn bộ các phép xử lý dữ liệu chung từ ICommonRepository.
    /// </summary>
    public interface ICategoryDAL : ICommonRepository<Category>
    {
    }

    /// <summary>
    /// Giao diện tương thích cho Repository Thể loại (ICategoryRepository).
    /// </summary>
    public interface ICategoryRepository : ICategoryDAL
    {
    }

    /// <summary>
    /// Giao diện tương thích tên số nhiều ICategoriesRepository.
    /// </summary>
    public interface ICategoriesRepository : ICategoryRepository
    {
    }
}
