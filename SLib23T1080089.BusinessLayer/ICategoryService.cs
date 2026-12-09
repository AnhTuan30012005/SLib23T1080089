using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Giao diện định nghĩa các nghiệp vụ điều phối, kiểm tra và xử lý dữ liệu thể loại sách (Categories).
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Lấy toàn bộ danh sách thể loại trong hệ thống.
        /// </summary>
        /// <returns>Danh sách chứa tất cả thể loại</returns>
        Task<List<Category>> GetAllCategoriesAsync();

        /// <summary>
        /// Lấy thông tin chi tiết của một thể loại theo mã định danh (Id).
        /// </summary>
        /// <param name="categoryId">Mã định danh thể loại (phải > 0)</param>
        /// <returns>Đối tượng Category</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy thể loại tương ứng trong CSDL</exception>
        Task<Category> GetCategoryByIdAsync(int categoryId);

        /// <summary>
        /// Thêm mới một thể loại vào hệ thống sau khi đã kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="category">Đối tượng thể loại cần thêm mới</param>
        /// <returns>Mã thể loại vừa được tạo mới trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng thể loại truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi thông tin thể loại không hợp lệ</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc ghi dữ liệu vào CSDL thất bại</exception>
        Task<int> AddCategoryAsync(Category category);

        /// <summary>
        /// Cập nhật thông tin thể loại đã tồn tại sau khi kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="category">Đối tượng thể loại chứa thông tin cập nhật (CategoryId > 0)</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng thể loại truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại hoặc thông tin cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy thể loại tương ứng để cập nhật</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc cập nhật dữ liệu vào CSDL thất bại</exception>
        Task<bool> UpdateCategoryAsync(Category category);

        /// <summary>
        /// Xóa một thể loại khỏi hệ thống sau khi kiểm tra ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="categoryId">Mã định danh thể loại cần xóa (phải > 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi thể loại không tồn tại trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thể loại đang có sách liên kết hoặc có thể loại con</exception>
        Task<bool> DeleteCategoryAsync(int categoryId);

        /// <summary>
        /// Kiểm tra xem thể loại có đang được liên kết với sách hoặc có thể loại con hay không.
        /// </summary>
        /// <param name="categoryId">Mã định danh thể loại cần kiểm tra (phải > 0)</param>
        /// <returns>True nếu đang có sách liên kết hoặc có thể loại con, ngược lại False</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        Task<bool> InUseAsync(int categoryId);

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt / vô hiệu hóa) của thể loại (xóa mềm).
        /// </summary>
        /// <param name="categoryId">Mã thể loại cần đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu đổi trạng thái thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy thể loại</exception>
        Task<bool> ChangeStatusAsync(int categoryId, bool isActive);

        /// <summary>
        /// Tìm kiếm thể loại theo từ khóa trong tên hoặc mô tả.
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm (có thể null hoặc rỗng)</param>
        /// <returns>Danh sách thể loại khớp với từ khóa</returns>
        Task<List<Category>> SearchCategoriesAsync(string? keyword);

        /// <summary>
        /// Lấy danh sách các thể loại gốc cao nhất (không có thể loại cha).
        /// </summary>
        /// <returns>Danh sách thể loại gốc</returns>
        Task<List<Category>> GetRootCategoriesAsync();

        /// <summary>
        /// Lấy danh sách các thể loại con trực tiếp thuộc một thể loại cha.
        /// </summary>
        /// <param name="parentCategoryId">Mã thể loại cha</param>
        /// <returns>Danh sách thể loại con</returns>
        Task<List<Category>> GetSubCategoriesAsync(int parentCategoryId);
    }
}
