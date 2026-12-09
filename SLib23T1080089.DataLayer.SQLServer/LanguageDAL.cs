using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cài đặt các phép xử lý dữ liệu cho bảng Languages (Ngôn ngữ sách) trên SQL Server bằng Dapper.
    /// Kế thừa BaseDAL và triển khai giao diện ILanguageDAL.
    /// </summary>
    public class LanguageDAL : BaseDAL, ILanguageDAL
    {
        /// <summary>
        /// Khởi tạo LanguageDAL sử dụng chuỗi kết nối toàn cục từ DbHelper.
        /// </summary>
        public LanguageDAL() : base()
        {
        }

        /// <summary>
        /// Khởi tạo LanguageDAL với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public LanguageDAL(string connectionString) : base(connectionString)
        {
        }

        /// <summary>
        /// Lấy toàn bộ danh sách ngôn ngữ từ CSDL, sắp xếp theo tên ngôn ngữ.
        /// </summary>
        /// <returns>Danh sách chứa tất cả các ngôn ngữ</returns>
        public async Task<List<Language>> ListAsync()
        {
            using var connection = GetConnection();
            const string sql = @"SELECT LanguageId, LanguageCode, LanguageName, IsActive 
                                 FROM dbo.Languages 
                                 ORDER BY LanguageName;";
            var result = await connection.QueryAsync<Language>(sql);
            return result.AsList();
        }

        /// <summary>
        /// Lấy thông tin chi tiết một ngôn ngữ theo mã định danh (LanguageId).
        /// </summary>
        /// <param name="id">Mã ngôn ngữ cần tìm</param>
        /// <returns>Đối tượng Language hoặc null nếu không tồn tại</returns>
        public async Task<Language?> GetAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT LanguageId, LanguageCode, LanguageName, IsActive 
                                 FROM dbo.Languages 
                                 WHERE LanguageId = @Id;";
            return await connection.QueryFirstOrDefaultAsync<Language>(sql, new { Id = id });
        }

        /// <summary>
        /// Thêm mới một ngôn ngữ vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu ngôn ngữ cần thêm mới</param>
        /// <returns>Mã LanguageId tự tăng vừa sinh ra nếu thành công, hoặc 0 nếu thất bại</returns>
        public async Task<int> AddAsync(Language data)
        {
            using var connection = GetConnection();
            const string sql = @"INSERT INTO dbo.Languages (LanguageCode, LanguageName, IsActive)
                                 VALUES (@LanguageCode, @LanguageName, @IsActive);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin của ngôn ngữ đã có trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu ngôn ngữ với thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công, ngược lại False</returns>
        public async Task<bool> UpdateAsync(Language data)
        {
            using var connection = GetConnection();
            const string sql = @"UPDATE dbo.Languages
                                 SET LanguageCode = @LanguageCode,
                                     LanguageName = @LanguageName,
                                     IsActive = @IsActive
                                 WHERE LanguageId = @LanguageId;";
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Xóa ngôn ngữ khỏi CSDL dựa vào mã LanguageId.
        /// </summary>
        /// <param name="id">Mã ngôn ngữ cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"DELETE FROM dbo.Languages WHERE LanguageId = @Id;";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra xem ngôn ngữ có đang được tham chiếu bởi bất kỳ đầu sách nào trong bảng Books hay không.
        /// </summary>
        /// <param name="id">Mã ngôn ngữ cần kiểm tra</param>
        /// <returns>True nếu ngôn ngữ đang được sử dụng ở bảng Books, ngược lại False</returns>
        public async Task<bool> InUserAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT COUNT(1) FROM dbo.Books WHERE LanguageId = @Id;";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
