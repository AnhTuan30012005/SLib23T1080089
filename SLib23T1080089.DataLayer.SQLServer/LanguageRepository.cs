using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Repository xử lý dữ liệu cho bảng Languages (Ngôn ngữ sách).
    /// Kế thừa CommonRepository&lt;Language&gt; và cài đặt interface ILanguageDAL.
    /// </summary>
    public class LanguageRepository : CommonRepository<Language>, ILanguageRepository, ILanguagesRepository, ILanguageDAL
    {
        /// <summary>
        /// Khởi tạo LanguageRepository với chuỗi kết nối mặc định từ DbHelper.
        /// </summary>
        public LanguageRepository() : base()
        {
        }

        /// <summary>
        /// Khởi tạo LanguageRepository với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public LanguageRepository(string connectionString) : base(connectionString)
        {
        }
    }
}
