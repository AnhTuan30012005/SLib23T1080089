using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Repository xử lý dữ liệu cho bảng Locations (Vị trí lưu trữ sách).
    /// Kế thừa CommonRepository&lt;Location&gt; và cài đặt interface ILocationDAL.
    /// </summary>
    public class LocationRepository : CommonRepository<Location>, ILocationRepository, ILocationsRepository, ILocationDAL
    {
        /// <summary>
        /// Khởi tạo LocationRepository với chuỗi kết nối mặc định từ DbHelper.
        /// </summary>
        public LocationRepository() : base()
        {
        }

        /// <summary>
        /// Khởi tạo LocationRepository với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public LocationRepository(string connectionString) : base(connectionString)
        {
        }
    }
}
