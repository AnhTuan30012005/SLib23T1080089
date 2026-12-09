using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cài đặt các phép xử lý dữ liệu cho bảng Categories (Thể loại / Chủ đề) trên SQL Server bằng Dapper.
    /// Kế thừa BaseDAL và triển khai giao diện ICategoryDAL.
    /// </summary>
    public class CategoryDAL : BaseDAL, ICategoryDAL
    {
        /// <summary>
        /// Khởi tạo CategoryDAL sử dụng chuỗi kết nối toàn cục từ DbHelper.
        /// </summary>
        public CategoryDAL() : base()
        {
        }

        /// <summary>
        /// Khởi tạo CategoryDAL với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public CategoryDAL(string connectionString) : base(connectionString)
        {
        }

        /// <summary>
        /// Lấy toàn bộ danh sách thể loại từ CSDL, sắp xếp theo tên thể loại.
        /// </summary>
        /// <returns>Danh sách chứa tất cả các thể loại</returns>
        public async Task<List<Category>> ListAsync()
        {
            using var connection = GetConnection();
            const string sql = @"SELECT CategoryId, CategoryName, ParentCategoryId, Description, IsActive 
                                 FROM dbo.Categories 
                                 ORDER BY CategoryName;";
            var result = await connection.QueryAsync<Category>(sql);
            return result.AsList();
        }

        /// <summary>
        /// Lấy thông tin chi tiết một thể loại theo mã định danh (CategoryId).
        /// </summary>
        /// <param name="id">Mã thể loại cần tìm</param>
        /// <returns>Đối tượng Category hoặc null nếu không tồn tại</returns>
        public async Task<Category?> GetAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT CategoryId, CategoryName, ParentCategoryId, Description, IsActive 
                                 FROM dbo.Categories 
                                 WHERE CategoryId = @Id;";
            return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        }

        /// <summary>
        /// Thêm mới một thể loại vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu thể loại cần thêm mới</param>
        /// <returns>Mã CategoryId tự tăng vừa sinh ra nếu thành công, hoặc 0 nếu thất bại</returns>
        public async Task<int> AddAsync(Category data)
        {
            using var connection = GetConnection();
            const string sql = @"INSERT INTO dbo.Categories (CategoryName, ParentCategoryId, Description, IsActive)
                                 VALUES (@CategoryName, @ParentCategoryId, @Description, @IsActive);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin của thể loại đã tồn tại trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu thể loại với thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công, ngược lại False</returns>
        public async Task<bool> UpdateAsync(Category data)
        {
            using var connection = GetConnection();
            const string sql = @"UPDATE dbo.Categories
                                 SET CategoryName = @CategoryName,
                                     ParentCategoryId = @ParentCategoryId,
                                     Description = @Description,
                                     IsActive = @IsActive
                                 WHERE CategoryId = @CategoryId;";
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Xóa thể loại khỏi CSDL dựa vào mã CategoryId.
        /// </summary>
        /// <param name="id">Mã thể loại cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"DELETE FROM dbo.Categories WHERE CategoryId = @Id;";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra xem thể loại có đang có sách tham chiếu (BookCategories) hoặc đang làm thể loại cha của thể loại khác hay không.
        /// </summary>
        /// <param name="id">Mã thể loại cần kiểm tra</param>
        /// <returns>True nếu thể loại đang được sử dụng hoặc có thể loại con, ngược lại False</returns>
        public async Task<bool> InUserAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT (SELECT COUNT(1) FROM dbo.BookCategories WHERE CategoryId = @Id)
                                      + (SELECT COUNT(1) FROM dbo.Categories WHERE ParentCategoryId = @Id);";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
