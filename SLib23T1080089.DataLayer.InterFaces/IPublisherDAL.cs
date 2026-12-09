using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu cho bảng Publishers (Nhà xuất bản).
    /// Kế thừa toàn bộ các phép xử lý dữ liệu chung từ ICommonRepository.
    /// </summary>
    public interface IPublisherDAL : ICommonRepository<Publisher>
    {
    }

    /// <summary>
    /// Giao diện tương thích cho Repository Nhà xuất bản (IPublisherRepository).
    /// </summary>
    public interface IPublisherRepository : IPublisherDAL
    {
    }

    /// <summary>
    /// Giao diện tương thích tên số nhiều IPublishersRepository.
    /// </summary>
    public interface IPublishersRepository : IPublisherRepository
    {
    }
}
