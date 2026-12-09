using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu cho bảng MemberTypes (Loại bạn đọc & Chính sách mượn).
    /// Kế thừa toàn bộ các phép xử lý dữ liệu chung từ ICommonRepository.
    /// </summary>
    public interface IMemberTypeDAL : ICommonRepository<MemberType>
    {
    }

    /// <summary>
    /// Giao diện tương thích cho Repository Loại bạn đọc (IMemberTypeRepository).
    /// </summary>
    public interface IMemberTypeRepository : IMemberTypeDAL
    {
    }

    /// <summary>
    /// Giao diện tương thích tên số nhiều IMemberTypesRepository.
    /// </summary>
    public interface IMemberTypesRepository : IMemberTypeRepository
    {
    }
}
