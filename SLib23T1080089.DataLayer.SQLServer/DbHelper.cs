using Microsoft.Data.SqlClient;
using System.Data;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp tiện ích cung cấp phương thức khởi tạo kết nối đến cơ sở dữ liệu SQL Server.
    /// Quản lý chuỗi kết nối tập trung và cấp phát IDbConnection phục vụ thực thi truy vấn qua Dapper.
    /// </summary>
    public static class DbHelper
    {
        /// <summary>
        /// Chuỗi kết nối tới cơ sở dữ liệu LibraryManagementDB trên SQL Server.
        /// Được gán khi ứng dụng khởi chạy (từ appsettings.json hoặc code cấu hình).
        /// </summary>
        public static string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// Khởi tạo và trả về đối tượng kết nối SqlConnection dưới dạng IDbConnection.
        /// Dapper sẽ tự động quản lý việc mở và đóng kết nối khi thực thi lệnh.
        /// </summary>
        /// <returns>Đối tượng kết nối IDbConnection (SqlConnection)</returns>
        public static IDbConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Khởi tạo và mở kết nối bất đồng bộ tới cơ sở dữ liệu SQL Server.
        /// </summary>
        /// <returns>Đối tượng SqlConnection đã được mở sẵn kết nối</returns>
        public static async Task<SqlConnection> GetOpenConnectionAsync()
        {
            var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            return connection;
        }
    }
}
