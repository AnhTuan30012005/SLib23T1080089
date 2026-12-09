using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu cho bảng Locations (Vị trí lưu trữ sách).
    /// Kế thừa toàn bộ các phép xử lý dữ liệu chung từ ICommonRepository.
    /// </summary>
    public interface ILocationDAL : ICommonRepository<Location>
    {
    }

    /// <summary>
    /// Giao diện tương thích cho Repository Vị trí lưu trữ (ILocationRepository).
    /// </summary>
    public interface ILocationRepository : ILocationDAL
    {
    }

    /// <summary>
    /// Giao diện tương thích tên số nhiều ILocationsRepository.
    /// </summary>
    public interface ILocationsRepository : ILocationRepository
    {
    }
}
