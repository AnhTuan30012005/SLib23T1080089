using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Repository xử lý dữ liệu cho bảng Authors (Tác giả).
    /// Kế thừa CommonRepository&lt;Author&gt; và cài đặt interface IAuthorRepository, IAuthorsRepository, IAuthorDAL.
    /// </summary>
    public class AuthorRepository : CommonRepository<Author>, IAuthorRepository, IAuthorsRepository, IAuthorDAL
    {
        /// <summary>
        /// Khởi tạo AuthorRepository với chuỗi kết nối mặc định từ DbHelper.
        /// </summary>
        public AuthorRepository() : base()
        {
        }

        /// <summary>
        /// Khởi tạo AuthorRepository với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public AuthorRepository(string connectionString) : base(connectionString)
        {
        }
    }
}
