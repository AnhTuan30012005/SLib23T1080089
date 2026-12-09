using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Giao diện định nghĩa các nghiệp vụ điều phối, kiểm tra và xử lý dữ liệu tác giả (Authors).
    /// </summary>
    public interface IAuthorService
    {
        /// <summary>
        /// Lấy toàn bộ danh sách tác giả trong hệ thống.
        /// </summary>
        /// <returns>Danh sách chứa tất cả tác giả</returns>
        Task<List<Author>> GetAllAuthorsAsync();

        /// <summary>
        /// Lấy thông tin chi tiết của một tác giả theo mã định danh (Id).
        /// </summary>
        /// <param name="authorId">Mã định danh tác giả (phải > 0)</param>
        /// <returns>Đối tượng Author</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy tác giả tương ứng trong CSDL</exception>
        Task<Author> GetAuthorByIdAsync(int authorId);

        /// <summary>
        /// Thêm mới một tác giả vào hệ thống sau khi đã kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="author">Đối tượng tác giả cần thêm mới</param>
        /// <returns>Mã tác giả vừa được tạo mới trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng tác giả truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi thông tin tác giả không hợp lệ (tên trống, độ dài vượt quá 200 ký tự, ngày sinh/ngày mất không hợp lệ)</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc ghi dữ liệu vào CSDL thất bại</exception>
        Task<int> AddAuthorAsync(Author author);

        /// <summary>
        /// Cập nhật thông tin tác giả đã tồn tại sau khi kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="author">Đối tượng tác giả chứa thông tin cập nhật (AuthorId > 0)</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng tác giả truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả hoặc thông tin cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy tác giả tương ứng để cập nhật</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc cập nhật dữ liệu vào CSDL thất bại</exception>
        Task<bool> UpdateAuthorAsync(Author author);

        /// <summary>
        /// Xóa một tác giả khỏi hệ thống sau khi kiểm tra ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="authorId">Mã định danh tác giả cần xóa (phải > 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi tác giả không tồn tại trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi tác giả đang có sách liên kết trong hệ thống (ràng buộc khóa ngoại) hoặc xóa thất bại</exception>
        Task<bool> DeleteAuthorAsync(int authorId);

        /// <summary>
        /// Kiểm tra xem tác giả có đang được liên kết với bất kỳ đầu sách nào trong hệ thống thư viện hay không.
        /// </summary>
        /// <param name="authorId">Mã định danh tác giả cần kiểm tra (phải > 0)</param>
        /// <returns>True nếu đang có sách liên kết, ngược lại False</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        Task<bool> InUseAsync(int authorId);

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt / vô hiệu hóa) của tác giả (xóa mềm).
        /// </summary>
        /// <param name="authorId">Mã tác giả cần đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu đổi trạng thái thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy tác giả</exception>
        Task<bool> ChangeStatusAsync(int authorId, bool isActive);

        /// <summary>
        /// Tìm kiếm tác giả theo từ khóa trong tên hoặc tiểu sử.
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm (có thể null hoặc rỗng)</param>
        /// <returns>Danh sách tác giả khớp với từ khóa</returns>
        Task<List<Author>> SearchAuthorsAsync(string? keyword);
    }
}
