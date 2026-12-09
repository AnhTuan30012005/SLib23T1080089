using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Repository xử lý dữ liệu cho bảng Publishers (Nhà xuất bản).
    /// Kế thừa CommonRepository&lt;Publisher&gt; và cài đặt interface IPublisherDAL.
    /// </summary>
    public class PublisherRepository : CommonRepository<Publisher>, IPublisherRepository, IPublishersRepository, IPublisherDAL
    {
        /// <summary>
        /// Khởi tạo PublisherRepository với chuỗi kết nối mặc định từ DbHelper.
        /// </summary>
        public PublisherRepository() : base()
        {
        }

        /// <summary>
        /// Khởi tạo PublisherRepository với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public PublisherRepository(string connectionString) : base(connectionString)
        {
        }
    }
}
