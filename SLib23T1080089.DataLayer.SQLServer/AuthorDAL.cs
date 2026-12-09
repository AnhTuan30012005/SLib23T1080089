using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cài đặt các phép xử lý dữ liệu cho bảng Authors (Tác giả) trên SQL Server bằng Dapper.
    /// Kế thừa BaseDAL và triển khai giao diện IAuthorRepository, IAuthorsRepository, IAuthorDAL.
    /// </summary>
    public class AuthorDAL : BaseDAL, IAuthorRepository, IAuthorsRepository, IAuthorDAL
    {
        /// <summary>
        /// Khởi tạo AuthorDAL sử dụng chuỗi kết nối toàn cục từ DbHelper.
        /// </summary>
        public AuthorDAL() : base()
        {
        }

        /// <summary>
        /// Khởi tạo AuthorDAL với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public AuthorDAL(string connectionString) : base(connectionString)
        {
        }

        /// <summary>
        /// Lấy toàn bộ danh sách tác giả từ CSDL, sắp xếp theo tên tác giả.
        /// </summary>
        /// <returns>Danh sách chứa tất cả tác giả</returns>
        public async Task<List<Author>> ListAsync()
        {
            using var connection = GetConnection();
            const string sql = @"SELECT AuthorId, AuthorName, Biography, BirthDate, DeathDate, IsActive 
                                 FROM dbo.Authors 
                                 ORDER BY AuthorName;";
            var result = await connection.QueryAsync<Author>(sql);
            return result.AsList();
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một tác giả theo mã định danh (AuthorId).
        /// </summary>
        /// <param name="id">Mã tác giả cần tìm</param>
        /// <returns>Đối tượng Author hoặc null nếu không tìm thấy</returns>
        public async Task<Author?> GetAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT AuthorId, AuthorName, Biography, BirthDate, DeathDate, IsActive 
                                 FROM dbo.Authors 
                                 WHERE AuthorId = @Id;";
            return await connection.QueryFirstOrDefaultAsync<Author>(sql, new { Id = id });
        }

        /// <summary>
        /// Thêm mới một tác giả vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu tác giả cần thêm mới</param>
        /// <returns>Mã AuthorId tự tăng vừa sinh ra nếu thành công, hoặc 0 nếu thất bại</returns>
        public async Task<int> AddAsync(Author data)
        {
            using var connection = GetConnection();
            const string sql = @"INSERT INTO dbo.Authors (AuthorName, Biography, BirthDate, DeathDate, IsActive)
                                 VALUES (@AuthorName, @Biography, @BirthDate, @DeathDate, @IsActive);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin của tác giả đã tồn tại trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu tác giả với thông tin cập nhật</param>
        /// <returns>True nếu cập nhật thành công, ngược lại False</returns>
        public async Task<bool> UpdateAsync(Author data)
        {
            using var connection = GetConnection();
            const string sql = @"UPDATE dbo.Authors
                                 SET AuthorName = @AuthorName,
                                     Biography = @Biography,
                                     BirthDate = @BirthDate,
                                     DeathDate = @DeathDate,
                                     IsActive = @IsActive
                                 WHERE AuthorId = @AuthorId;";
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Xóa tác giả khỏi CSDL dựa vào mã AuthorId.
        /// </summary>
        /// <param name="id">Mã tác giả cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"DELETE FROM dbo.Authors WHERE AuthorId = @Id;";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra xem tác giả có đang được liên kết với bất kỳ đầu sách nào trong bảng BookAuthors hay không.
        /// </summary>
        /// <param name="id">Mã tác giả cần kiểm tra</param>
        /// <returns>True nếu tác giả đang có sách liên kết (không được xóa cứng), ngược lại False</returns>
        public async Task<bool> InUserAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT COUNT(1) FROM dbo.BookAuthors WHERE AuthorId = @Id;";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
