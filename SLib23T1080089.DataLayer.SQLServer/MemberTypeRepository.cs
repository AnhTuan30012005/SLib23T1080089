using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Repository xử lý dữ liệu cho bảng MemberTypes (Loại bạn đọc & Chính sách mượn).
    /// Kế thừa CommonRepository&lt;MemberType&gt; và cài đặt interface IMemberTypeDAL.
    /// </summary>
    public class MemberTypeRepository : CommonRepository<MemberType>, IMemberTypeRepository, IMemberTypesRepository, IMemberTypeDAL
    {
        /// <summary>
        /// Khởi tạo MemberTypeRepository với chuỗi kết nối mặc định từ DbHelper.
        /// </summary>
        public MemberTypeRepository() : base()
        {
        }

        /// <summary>
        /// Khởi tạo MemberTypeRepository với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public MemberTypeRepository(string connectionString) : base(connectionString)
        {
        }
    }
}
