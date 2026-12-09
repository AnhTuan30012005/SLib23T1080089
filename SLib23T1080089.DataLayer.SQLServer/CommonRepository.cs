using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;
using System.Reflection;

namespace SLib23T1080089.DataLayer.SQLServer
{
    /// <summary>
    /// Lớp cài đặt Generic Repository dùng chung cho các bảng danh mục bằng Dapper.
    /// Triển khai giao diện ICommonRepository&lt;T&gt; và kế thừa BaseDAL.
    /// Áp dụng cho 6 bảng: Authors, Languages, Publishers, Categories, Locations, MemberTypes.
    /// </summary>
    /// <typeparam name="T">Kiểu thực thể dữ liệu (POCO Entity)</typeparam>
    public class CommonRepository<T> : BaseDAL, ICommonRepository<T> where T : class
    {
        #region Cấu hình SQL tĩnh được khởi tạo một lần duy nhất cho mỗi kiểu T

        private static readonly string _tableName;
        private static readonly string _keyColumn;
        private static readonly string _orderByColumn;
        private static readonly string _inUseSql;
        private static readonly string _listSql;
        private static readonly string _getByIdSql;
        private static readonly string _insertSql;
        private static readonly string _updateSql;
        private static readonly string _deleteSql;

        static CommonRepository()
        {
            var type = typeof(T);

            // 1. Xác định tên bảng, khóa chính và câu lệnh kiểm tra tham chiếu cho từng bảng
            if (type == typeof(Author))
            {
                _tableName = "dbo.Authors";
                _keyColumn = "AuthorId";
                _orderByColumn = "AuthorName";
                _inUseSql = "SELECT COUNT(1) FROM dbo.BookAuthors WHERE AuthorId = @Id;";
            }
            else if (type == typeof(Language))
            {
                _tableName = "dbo.Languages";
                _keyColumn = "LanguageId";
                _orderByColumn = "LanguageName";
                _inUseSql = "SELECT COUNT(1) FROM dbo.Books WHERE LanguageId = @Id;";
            }
            else if (type == typeof(Publisher))
            {
                _tableName = "dbo.Publishers";
                _keyColumn = "PublisherId";
                _orderByColumn = "PublisherName";
                _inUseSql = "SELECT COUNT(1) FROM dbo.Books WHERE PublisherId = @Id;";
            }
            else if (type == typeof(Category))
            {
                _tableName = "dbo.Categories";
                _keyColumn = "CategoryId";
                _orderByColumn = "CategoryName";
                _inUseSql = @"SELECT (SELECT COUNT(1) FROM dbo.BookCategories WHERE CategoryId = @Id)
                                   + (SELECT COUNT(1) FROM dbo.Categories WHERE ParentCategoryId = @Id);";
            }
            else if (type == typeof(Location))
            {
                _tableName = "dbo.Locations";
                _keyColumn = "LocationId";
                _orderByColumn = "LocationName";
                _inUseSql = "SELECT COUNT(1) FROM dbo.BookCopies WHERE LocationId = @Id;";
            }
            else if (type == typeof(MemberType))
            {
                _tableName = "dbo.MemberTypes";
                _keyColumn = "MemberTypeId";
                _orderByColumn = "TypeName";
                _inUseSql = "SELECT COUNT(1) FROM dbo.Members WHERE MemberTypeId = @Id;";
            }
            else
            {
                _tableName = $"dbo.{type.Name}s";
                _keyColumn = $"{type.Name}Id";
                _orderByColumn = _keyColumn;
                _inUseSql = string.Empty;
            }

            // 2. Lấy danh sách các thuộc tính có thể đọc/ghi (Read/Write)
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                 .Where(p => p.CanRead && p.CanWrite)
                                 .ToList();

            // 3. Xây dựng câu lệnh SELECT
            _listSql = $"SELECT * FROM {_tableName} ORDER BY {_orderByColumn};";
            _getByIdSql = $"SELECT * FROM {_tableName} WHERE {_keyColumn} = @Id;";
            _deleteSql = $"DELETE FROM {_tableName} WHERE {_keyColumn} = @Id;";

            // 4. Xây dựng câu lệnh INSERT (bỏ qua cột khóa chính tự tăng)
            var insertProps = properties.Where(p => !string.Equals(p.Name, _keyColumn, StringComparison.OrdinalIgnoreCase)).ToList();
            var insertColumns = string.Join(", ", insertProps.Select(p => p.Name));
            var insertValues = string.Join(", ", insertProps.Select(p => $"@{p.Name}"));
            _insertSql = $"INSERT INTO {_tableName} ({insertColumns}) VALUES ({insertValues}); SELECT CAST(SCOPE_IDENTITY() AS INT);";

            // 5. Xây dựng câu lệnh UPDATE (bỏ qua khóa chính và CreatedAt)
            var updateProps = insertProps.Where(p => !string.Equals(p.Name, "CreatedAt", StringComparison.OrdinalIgnoreCase)).ToList();
            var updateSetClause = string.Join(", ", updateProps.Select(p => $"{p.Name} = @{p.Name}"));
            _updateSql = $"UPDATE {_tableName} SET {updateSetClause} WHERE {_keyColumn} = @{_keyColumn};";
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Khởi tạo CommonRepository sử dụng chuỗi kết nối toàn cục từ DbHelper.ConnectionString.
        /// </summary>
        public CommonRepository() : base()
        {
        }

        /// <summary>
        /// Khởi tạo CommonRepository với chuỗi kết nối chỉ định cụ thể.
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public CommonRepository(string connectionString) : base(connectionString)
        {
        }

        #endregion

        #region ICommonRepository Implementation

        /// <summary>
        /// Lấy toàn bộ danh sách dữ liệu từ CSDL của bảng tương ứng với kiểu T.
        /// </summary>
        /// <returns>Danh sách tất cả các bản ghi đối tượng T</returns>
        public async Task<List<T>> ListAsync()
        {
            using var connection = GetConnection();
            var result = await connection.QueryAsync<T>(_listSql);
            return result.AsList();
        }

        /// <summary>
        /// Lấy một bản ghi dữ liệu theo mã định danh (Id).
        /// </summary>
        /// <param name="id">Mã định danh (khóa chính) của bản ghi cần lấy</param>
        /// <returns>Đối tượng bản ghi T tìm thấy hoặc null nếu không tồn tại</returns>
        public async Task<T?> GetAsync(int id)
        {
            using var connection = GetConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(_getByIdSql, new { Id = id });
        }

        /// <summary>
        /// Thêm mới một bản ghi dữ liệu vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu đối tượng T cần thêm mới</param>
        /// <returns>Mã định danh tự tăng vừa được sinh ra nếu thành công (id > 0), hoặc 0 nếu thất bại</returns>
        public async Task<int> AddAsync(T data)
        {
            using var connection = GetConnection();
            return await connection.ExecuteScalarAsync<int>(_insertSql, data);
        }

        /// <summary>
        /// Cập nhật thông tin của một bản ghi dữ liệu đã tồn tại trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu đối tượng T với thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công ít nhất một dòng, ngược lại False</returns>
        public async Task<bool> UpdateAsync(T data)
        {
            using var connection = GetConnection();
            var rowsAffected = await connection.ExecuteAsync(_updateSql, data);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Xóa một bản ghi dữ liệu khỏi CSDL dựa vào mã định danh (Id).
        /// </summary>
        /// <param name="id">Mã định danh của bản ghi cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            var rowsAffected = await connection.ExecuteAsync(_deleteSql, new { Id = id });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra xem một bản ghi có dữ liệu phát sinh hoặc đang được tham chiếu từ các bảng khác hay không.
        /// </summary>
        /// <param name="id">Mã định danh của bản ghi cần kiểm tra</param>
        /// <returns>True nếu bản ghi đang được sử dụng (không được xóa cứng), ngược lại False</returns>
        public async Task<bool> InUserAsync(int id)
        {
            if (string.IsNullOrEmpty(_inUseSql))
                return false;

            using var connection = GetConnection();
            var count = await connection.ExecuteScalarAsync<int>(_inUseSql, new { Id = id });
            return count > 0;
        }

        /// <summary>
        /// Phương thức tiện ích tương đương InUserAsync (InUseAsync): Kiểm tra xem bản ghi có đang được sử dụng hay không.
        /// </summary>
        /// <param name="id">Mã định danh của bản ghi cần kiểm tra</param>
        /// <returns>True nếu bản ghi đang có dữ liệu tham chiếu, ngược lại False</returns>
        public Task<bool> InUseAsync(int id) => InUserAsync(id);

        #endregion
    }
}
