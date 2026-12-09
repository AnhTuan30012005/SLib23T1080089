using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Repository xử lý dữ liệu cho bảng Categories (Thể loại / Chủ đề).
    /// Kế thừa CommonRepository&lt;Category&gt; và cài đặt interface ICategoryDAL.
    /// </summary>
    public class CategoryRepository : CommonRepository<Category>, ICategoryRepository, ICategoriesRepository, ICategoryDAL
    {
        /// <summary>
        /// Khởi tạo CategoryRepository với chuỗi kết nối mặc định từ DbHelper.
        /// </summary>
        public CategoryRepository() : base()
        {
        }

        /// <summary>
        /// Khởi tạo CategoryRepository với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public CategoryRepository(string connectionString) : base(connectionString)
        {
        }
    }
}
