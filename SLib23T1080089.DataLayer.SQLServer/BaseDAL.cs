using Microsoft.Data.SqlClient;
using System.Data;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cơ sở (Base Class) cho các lớp truy xuất dữ liệu trong tầng SQLServer.
    /// Hỗ trợ linh hoạt cả việc dùng chuỗi kết nối từ DbHelper.ConnectionString 
    /// hoặc truyền chuỗi kết nối qua Constructor (Dependency Injection).
    /// </summary>
    public abstract class BaseDAL
    {
        private readonly string? _connectionString;

        /// <summary>
        /// Khởi tạo BaseDAL sử dụng chuỗi kết nối chung từ DbHelper.ConnectionString.
        /// </summary>
        protected BaseDAL()
        {
        }

        /// <summary>
        /// Khởi tạo BaseDAL với chuỗi kết nối được chỉ định cụ thể.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        protected BaseDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tạo và trả về đối tượng kết nối IDbConnection để thực thi truy vấn Dapper.
        /// </summary>
        /// <returns>Đối tượng IDbConnection sẵn sàng thực thi</returns>
        protected IDbConnection GetConnection()
        {
            return !string.IsNullOrEmpty(_connectionString)
                ? new SqlConnection(_connectionString)
                : DbHelper.GetConnection();
        }
    }
}
