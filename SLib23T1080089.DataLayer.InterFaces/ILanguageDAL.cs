using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu cho bảng Languages (Ngôn ngữ sách).
    /// Kế thừa toàn bộ các phép xử lý dữ liệu chung từ ICommonRepository.
    /// </summary>
    public interface ILanguageDAL : ICommonRepository<Language>
    {
    }

    /// <summary>
    /// Giao diện tương thích cho Repository Ngôn ngữ (ILanguageRepository).
    /// </summary>
    public interface ILanguageRepository : ILanguageDAL
    {
    }

    /// <summary>
    /// Giao diện tương thích tên số nhiều ILanguagesRepository.
    /// </summary>
    public interface ILanguagesRepository : ILanguageRepository
    {
    }
}
