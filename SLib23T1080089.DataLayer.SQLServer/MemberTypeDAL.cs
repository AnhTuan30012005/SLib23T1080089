using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cài đặt các phép xử lý dữ liệu cho bảng MemberTypes (Loại bạn đọc & Chính sách mượn) trên SQL Server bằng Dapper.
    /// Kế thừa BaseDAL và triển khai giao diện IMemberTypeDAL.
    /// </summary>
    public class MemberTypeDAL : BaseDAL, IMemberTypeDAL
    {
        /// <summary>
        /// Khởi tạo MemberTypeDAL sử dụng chuỗi kết nối toàn cục từ DbHelper.
        /// </summary>
        public MemberTypeDAL() : base()
        {
        }

        /// <summary>
        /// Khởi tạo MemberTypeDAL với chuỗi kết nối chỉ định.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public MemberTypeDAL(string connectionString) : base(connectionString)
        {
        }

        /// <summary>
        /// Lấy toàn bộ danh sách loại bạn đọc từ CSDL, sắp xếp theo tên loại.
        /// </summary>
        /// <returns>Danh sách chứa tất cả loại bạn đọc</returns>
        public async Task<List<MemberType>> ListAsync()
        {
            using var connection = GetConnection();
            const string sql = @"SELECT MemberTypeId, TypeName, MaxActiveLoans, LoanPeriodDays, MaxRenewals, IsActive 
                                 FROM dbo.MemberTypes 
                                 ORDER BY TypeName;";
            var result = await connection.QueryAsync<MemberType>(sql);
            return result.AsList();
        }

        /// <summary>
        /// Lấy thông tin chi tiết một loại bạn đọc theo mã định danh (MemberTypeId).
        /// </summary>
        /// <param name="id">Mã loại bạn đọc cần tìm</param>
        /// <returns>Đối tượng MemberType hoặc null nếu không tồn tại</returns>
        public async Task<MemberType?> GetAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT MemberTypeId, TypeName, MaxActiveLoans, LoanPeriodDays, MaxRenewals, IsActive 
                                 FROM dbo.MemberTypes 
                                 WHERE MemberTypeId = @Id;";
            return await connection.QueryFirstOrDefaultAsync<MemberType>(sql, new { Id = id });
        }

        /// <summary>
        /// Thêm mới một loại bạn đọc vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu loại bạn đọc cần thêm mới</param>
        /// <returns>Mã MemberTypeId tự tăng vừa sinh ra nếu thành công, hoặc 0 nếu thất bại</returns>
        public async Task<int> AddAsync(MemberType data)
        {
            using var connection = GetConnection();
            const string sql = @"INSERT INTO dbo.MemberTypes (TypeName, MaxActiveLoans, LoanPeriodDays, MaxRenewals, IsActive)
                                 VALUES (@TypeName, @MaxActiveLoans, @LoanPeriodDays, @MaxRenewals, @IsActive);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin của loại bạn đọc đã tồn tại trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu loại bạn đọc với thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công, ngược lại False</returns>
        public async Task<bool> UpdateAsync(MemberType data)
        {
            using var connection = GetConnection();
            const string sql = @"UPDATE dbo.MemberTypes
                                 SET TypeName = @TypeName,
                                     MaxActiveLoans = @MaxActiveLoans,
                                     LoanPeriodDays = @LoanPeriodDays,
                                     MaxRenewals = @MaxRenewals,
                                     IsActive = @IsActive
                                 WHERE MemberTypeId = @MemberTypeId;";
            var rowsAffected = await connection.ExecuteAsync(sql, data);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Xóa loại bạn đọc khỏi CSDL dựa vào mã MemberTypeId.
        /// </summary>
        /// <param name="id">Mã loại bạn đọc cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"DELETE FROM dbo.MemberTypes WHERE MemberTypeId = @Id;";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra xem loại bạn đọc có đang được gắn cho bất kỳ độc giả nào trong bảng Members hay không.
        /// </summary>
        /// <param name="id">Mã loại bạn đọc cần kiểm tra</param>
        /// <returns>True nếu đang có bạn đọc thuộc loại này, ngược lại False</returns>
        public async Task<bool> InUserAsync(int id)
        {
            using var connection = GetConnection();
            const string sql = @"SELECT COUNT(1) FROM dbo.Members WHERE MemberTypeId = @Id;";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
            return count > 0;
        }
    }
}
