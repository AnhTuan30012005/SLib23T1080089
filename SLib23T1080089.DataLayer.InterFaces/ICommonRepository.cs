namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện generic dùng chung (Generic Repository) định nghĩa các thao tác CRUD cơ bản 
    /// và kiểm tra ràng buộc tham chiếu dữ liệu cho các bảng danh mục trong hệ thống.
    /// Áp dụng cho: Authors, Languages, Publishers, Categories, Locations, MemberTypes.
    /// </summary>
    /// <typeparam name="T">Kiểu thực thể dữ liệu (POCO Entity class)</typeparam>
    public interface ICommonRepository<T> where T : class
    {
        /// <summary>
        /// Lấy danh sách toàn bộ dữ liệu của thực thể từ CSDL.
        /// </summary>
        /// <returns>Danh sách chứa tất cả các bản ghi đối tượng T</returns>
        Task<List<T>> ListAsync();

        /// <summary>
        /// Lấy thông tin chi tiết của một bản ghi dữ liệu dựa vào mã định danh (Id).
        /// </summary>
        /// <param name="id">Mã định danh (khóa chính) của bản ghi cần lấy</param>
        /// <returns>Thực thể tìm thấy hoặc null nếu không tồn tại</returns>
        Task<T?> GetAsync(int id);

        /// <summary>
        /// Bổ sung một bản ghi dữ liệu mới vào CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu thực thể cần thêm mới</param>
        /// <returns>Mã định danh tự tăng vừa sinh ra nếu thành công (id > 0), hoặc 0 nếu thất bại</returns>
        Task<int> AddAsync(T data);

        /// <summary>
        /// Cập nhật thông tin của một bản ghi dữ liệu đã tồn tại trong CSDL.
        /// </summary>
        /// <param name="data">Dữ liệu thực thể chứa các thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công ít nhất 1 dòng, ngược lại False</returns>
        Task<bool> UpdateAsync(T data);

        /// <summary>
        /// Xóa một bản ghi dữ liệu khỏi CSDL dựa vào mã định danh (Id).
        /// </summary>
        /// <param name="id">Mã định danh của bản ghi cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Kiểm tra xem một bản ghi có dữ liệu phát sinh hoặc đang được tham chiếu từ các bảng khác hay không (trước khi thực hiện xóa).
        /// </summary>
        /// <param name="id">Mã định danh của bản ghi cần kiểm tra</param>
        /// <returns>True nếu bản ghi đang có dữ liệu tham chiếu (đang được sử dụng), ngược lại False</returns>
        Task<bool> InUserAsync(int id);

        /// <summary>
        /// Phương thức tiện ích tương đương InUserAsync (InUseAsync): Kiểm tra xem bản ghi có đang được sử dụng hay không.
        /// </summary>
        /// <param name="id">Mã định danh của bản ghi cần kiểm tra</param>
        /// <returns>True nếu bản ghi đang có dữ liệu tham chiếu, ngược lại False</returns>
        Task<bool> InUseAsync(int id) => InUserAsync(id);
    }
}
