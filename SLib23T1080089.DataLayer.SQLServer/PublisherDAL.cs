using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cài đặt các phép xử lý dữ liệu cho bảng Publishers (Nhà xuất bản) trên SQL Server bằng Dapper.
    /// Kế thừa BaseDAL và triển khai giao diện IPublisherDAL.
    /// </summary>
    public class PublisherDAL : BaseDAL, IPublisherDAL
    {
        /// <summary>
        /// Khởi tạo PublisherDAL sử dụng chuỗi kết nối toàn cục từ DbHelper.
        /// </summary>
        public PublisherDAL() : base()
        {
        }

        /// <summary>
        /// Khởi tạo PublisherDAL với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public PublisherDAL(string connectionString) : base(connectionString)
        {
        }

        /// <summary>
        /// Lấy toàn bộ danh sách nhà xuất bản từ CSDL, sắp xếp theo tên nhà xuất bản.
        /// </summary>
        /// <returns>Danh sách chứa tất cả nhà xuất bản</returns>
        public async Task<List<Publisher>> ListAsync()
        {
            using var connection = GetConnection();
            const string sql = @"SELECT PublisherId, PublisherName, Address, Phone, Email, Website, IsActive, CreatedAt 
                                 FROM dbo.Publishers 
                                 ORDER BY PublisherName;";
            var result = await connection.QueryAsync<Publisher>(sql);
            return result.AsList();
        }

        /// <summary>
        /// Lấy thông tin chi tiết một nhà xuất bản theo mã định danh (PublisherId).
        /// </summary>
        /// <param name="id">Mã nhà xuất bản cần tìm</param>
        /// <returns>Đối tượng Publisher hoặc null nếu không tồn tại</returns>
        public async Task<Publisher?> GetAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT PublisherId, PublisherName, Address, Phone, Email, Website, IsActive, CreatedAt 
                                 FROM dbo.Publishers 
                                 WHERE PublisherId = @Id;";
            return await connection.QueryFirstOrDefaultAsync<Publisher>(sql, new { Id = id });
        }

        /// <summary>
        /// Thêm mới một nhà xuất bản vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu nhà xuất bản cần thêm mới</param>
        /// <returns>Mã PublisherId tự tăng vừa sinh ra nếu thành công, hoặc 0 nếu thất bại</returns>
        public async Task<int> AddAsync(Publisher data)
        {
            using var connection = GetConnection();
            const string sql = @"INSERT INTO dbo.Publishers (PublisherName, Address, Phone, Email, Website, IsActive, CreatedAt)
                                 VALUES (@PublisherName, @Address, @Phone, @Email, @Website, @IsActive, SYSDATETIME());
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin của nhà xuất bản đã tồn tại trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu nhà xuất bản với thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công, ngược lại False</returns>
        public async Task<bool> UpdateAsync(Publisher data)
        {
            using var connection = GetConnection();
            const string sql = @"UPDATE dbo.Publishers
                                 SET PublisherName = @PublisherName,
                                     Address = @Address,
                                     Phone = @Phone,
                                     Email = @Email,
                                     Website = @Website,
                                     IsActive = @IsActive
                                 WHERE PublisherId = @PublisherId;";
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Xóa nhà xuất bản khỏi CSDL dựa vào mã PublisherId.
        /// </summary>
        /// <param name="id">Mã nhà xuất bản cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"DELETE FROM dbo.Publishers WHERE PublisherId = @Id;";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra xem nhà xuất bản có đang được tham chiếu bởi bất kỳ đầu sách nào trong bảng Books hay không.
        /// </summary>
        /// <param name="id">Mã nhà xuất bản cần kiểm tra</param>
        /// <returns>True nếu nhà xuất bản đang có sách liên kết, ngược lại False</returns>
        public async Task<bool> InUserAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT COUNT(1) FROM dbo.Books WHERE PublisherId = @Id;";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
