using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cài đặt các phép xử lý dữ liệu cho bảng Locations (Vị trí lưu trữ sách) trên SQL Server bằng Dapper.
    /// Kế thừa BaseDAL và triển khai giao diện ILocationDAL.
    /// </summary>
    public class LocationDAL : BaseDAL, ILocationDAL
    {
        /// <summary>
        /// Khởi tạo LocationDAL sử dụng chuỗi kết nối toàn cục từ DbHelper.
        /// </summary>
        public LocationDAL() : base()
        {
        }

        /// <summary>
        /// Khởi tạo LocationDAL với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public LocationDAL(string connectionString) : base(connectionString)
        {
        }

        /// <summary>
        /// Lấy toàn bộ danh sách vị trí lưu trữ từ CSDL, sắp xếp theo tên vị trí.
        /// </summary>
        /// <returns>Danh sách chứa tất cả vị trí lưu trữ</returns>
        public async Task<List<Location>> ListAsync()
        {
            using var connection = GetConnection();
            const string sql = @"SELECT LocationId, LocationCode, LocationName, Floor, Room, Shelf, Description, IsActive 
                                 FROM dbo.Locations 
                                 ORDER BY LocationName;";
            var result = await connection.QueryAsync<Location>(sql);
            return result.AsList();
        }

        /// <summary>
        /// Lấy thông tin chi tiết một vị trí lưu trữ theo mã định danh (LocationId).
        /// </summary>
        /// <param name="id">Mã vị trí cần tìm</param>
        /// <returns>Đối tượng Location hoặc null nếu không tồn tại</returns>
        public async Task<Location?> GetAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT LocationId, LocationCode, LocationName, Floor, Room, Shelf, Description, IsActive 
                                 FROM dbo.Locations 
                                 WHERE LocationId = @Id;";
            return await connection.QueryFirstOrDefaultAsync<Location>(sql, new { Id = id });
        }

        /// <summary>
        /// Thêm mới một vị trí lưu trữ vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu vị trí cần thêm mới</param>
        /// <returns>Mã LocationId tự tăng vừa sinh ra nếu thành công, hoặc 0 nếu thất bại</returns>
        public async Task<int> AddAsync(Location data)
        {
            using var connection = GetConnection();
            const string sql = @"INSERT INTO dbo.Locations (LocationCode, LocationName, Floor, Room, Shelf, Description, IsActive)
                                 VALUES (@LocationCode, @LocationName, @Floor, @Room, @Shelf, @Description, @IsActive);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin của vị trí lưu trữ đã tồn tại trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu vị trí với thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công, ngược lại False</returns>
        public async Task<bool> UpdateAsync(Location data)
        {
            using var connection = GetConnection();
            const string sql = @"UPDATE dbo.Locations
                                 SET LocationCode = @LocationCode,
                                     LocationName = @LocationName,
                                     Floor = @Floor,
                                     Room = @Room,
                                     Shelf = @Shelf,
                                     Description = @Description,
                                     IsActive = @IsActive
                                 WHERE LocationId = @LocationId;";
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Xóa vị trí lưu trữ khỏi CSDL dựa vào mã LocationId.
        /// </summary>
        /// <param name="id">Mã vị trí cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"DELETE FROM dbo.Locations WHERE LocationId = @Id;";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra xem vị trí lưu trữ có đang chứa bất kỳ bản sao sách (BookCopies) nào hay không.
        /// </summary>
        /// <param name="id">Mã vị trí cần kiểm tra</param>
        /// <returns>True nếu đang có sách nằm ở vị trí này, ngược lại False</returns>
        public async Task<bool> InUserAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT COUNT(1) FROM dbo.BookCopies WHERE LocationId = @Id;";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
