using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Giao diện định nghĩa các nghiệp vụ điều phối, kiểm tra và xử lý dữ liệu vị trí lưu trữ sách (Locations).
    /// </summary>
    public interface ILocationService
    {
        /// <summary>
        /// Lấy toàn bộ danh sách vị trí lưu trữ sách trong hệ thống.
        /// </summary>
        /// <returns>Danh sách chứa tất cả vị trí</returns>
        Task<List<Location>> GetAllLocationsAsync();

        /// <summary>
        /// Lấy thông tin chi tiết của một vị trí theo mã định danh (Id).
        /// </summary>
        /// <param name="locationId">Mã định danh vị trí (phải > 0)</param>
        /// <returns>Đối tượng Location</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã vị trí không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy vị trí tương ứng trong CSDL</exception>
        Task<Location> GetLocationByIdAsync(int locationId);

        /// <summary>
        /// Lấy thông tin vị trí lưu trữ theo mã ký hiệu nghiệp vụ (LocationCode, ví dụ: 'LOC-T1-P101-K01').
        /// </summary>
        /// <param name="locationCode">Mã ký hiệu vị trí</param>
        /// <returns>Đối tượng Location hoặc null nếu không tồn tại</returns>
        Task<Location?> GetLocationByCodeAsync(string locationCode);

        /// <summary>
        /// Thêm mới một vị trí vào hệ thống sau khi đã kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="location">Đối tượng vị trí cần thêm mới</param>
        /// <returns>Mã vị trí vừa được tạo mới trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng vị trí truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi thông tin vị trí không hợp lệ hoặc mã vị trí đã tồn tại</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc ghi dữ liệu vào CSDL thất bại</exception>
        Task<int> AddLocationAsync(Location location);

        /// <summary>
        /// Cập nhật thông tin vị trí đã tồn tại sau khi kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="location">Đối tượng vị trí chứa thông tin cập nhật (LocationId > 0)</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng vị trí truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã vị trí hoặc thông tin cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy vị trí tương ứng để cập nhật</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc cập nhật dữ liệu vào CSDL thất bại</exception>
        Task<bool> UpdateLocationAsync(Location location);

        /// <summary>
        /// Xóa một vị trí khỏi hệ thống sau khi kiểm tra ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="locationId">Mã định danh vị trí cần xóa (phải > 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã vị trí không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi vị trí không tồn tại trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi vị trí đang chứa các bản sao sách (BookCopies)</exception>
        Task<bool> DeleteLocationAsync(int locationId);

        /// <summary>
        /// Kiểm tra xem vị trí có đang được sử dụng để chứa bản sao sách nào hay không.
        /// </summary>
        /// <param name="locationId">Mã định danh vị trí cần kiểm tra (phải > 0)</param>
        /// <returns>True nếu đang có sách lưu trữ tại vị trí này, ngược lại False</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã vị trí không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        Task<bool> InUseAsync(int locationId);

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt / vô hiệu hóa) của vị trí (xóa mềm).
        /// </summary>
        /// <param name="locationId">Mã vị trí cần đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu đổi trạng thái thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã vị trí không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy vị trí</exception>
        Task<bool> ChangeStatusAsync(int locationId, bool isActive);

        /// <summary>
        /// Tìm kiếm vị trí theo từ khóa trong mã, tên, tầng, phòng, kệ sách.
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm (có thể null hoặc rỗng)</param>
        /// <returns>Danh sách vị trí khớp với từ khóa</returns>
        Task<List<Location>> SearchLocationsAsync(string? keyword);
    }
}
