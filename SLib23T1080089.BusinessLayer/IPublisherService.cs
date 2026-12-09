using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Giao diện định nghĩa các nghiệp vụ điều phối, kiểm tra và xử lý dữ liệu nhà xuất bản (Publishers).
    /// </summary>
    public interface IPublisherService
    {
        /// <summary>
        /// Lấy toàn bộ danh sách nhà xuất bản trong hệ thống.
        /// </summary>
        /// <returns>Danh sách chứa tất cả nhà xuất bản</returns>
        Task<List<Publisher>> GetAllPublishersAsync();

        /// <summary>
        /// Lấy thông tin chi tiết của một nhà xuất bản theo mã định danh (Id).
        /// </summary>
        /// <param name="publisherId">Mã định danh nhà xuất bản (phải > 0)</param>
        /// <returns>Đối tượng Publisher</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã nhà xuất bản không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy nhà xuất bản tương ứng trong CSDL</exception>
        Task<Publisher> GetPublisherByIdAsync(int publisherId);

        /// <summary>
        /// Thêm mới một nhà xuất bản vào hệ thống sau khi đã kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="publisher">Đối tượng nhà xuất bản cần thêm mới</param>
        /// <returns>Mã nhà xuất bản vừa được tạo mới trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng nhà xuất bản truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi thông tin nhà xuất bản không hợp lệ</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc ghi dữ liệu vào CSDL thất bại</exception>
        Task<int> AddPublisherAsync(Publisher publisher);

        /// <summary>
        /// Cập nhật thông tin nhà xuất bản đã tồn tại sau khi kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="publisher">Đối tượng nhà xuất bản chứa thông tin cập nhật (PublisherId > 0)</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng nhà xuất bản truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã nhà xuất bản hoặc thông tin cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy nhà xuất bản tương ứng để cập nhật</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc cập nhật dữ liệu vào CSDL thất bại</exception>
        Task<bool> UpdatePublisherAsync(Publisher publisher);

        /// <summary>
        /// Xóa một nhà xuất bản khỏi hệ thống sau khi kiểm tra ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="publisherId">Mã định danh nhà xuất bản cần xóa (phải > 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã nhà xuất bản không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi nhà xuất bản không tồn tại trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi nhà xuất bản đang có sách liên kết trong hệ thống</exception>
        Task<bool> DeletePublisherAsync(int publisherId);

        /// <summary>
        /// Kiểm tra xem nhà xuất bản có đang được liên kết với bất kỳ đầu sách nào hay không.
        /// </summary>
        /// <param name="publisherId">Mã định danh nhà xuất bản cần kiểm tra (phải > 0)</param>
        /// <returns>True nếu đang có sách liên kết, ngược lại False</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã nhà xuất bản không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        Task<bool> InUseAsync(int publisherId);

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt / vô hiệu hóa) của nhà xuất bản (xóa mềm).
        /// </summary>
        /// <param name="publisherId">Mã nhà xuất bản cần đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu đổi trạng thái thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã nhà xuất bản không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy nhà xuất bản</exception>
        Task<bool> ChangeStatusAsync(int publisherId, bool isActive);

        /// <summary>
        /// Tìm kiếm nhà xuất bản theo từ khóa trong tên, địa chỉ, email, số điện thoại.
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm (có thể null hoặc rỗng)</param>
        /// <returns>Danh sách nhà xuất bản khớp với từ khóa</returns>
        Task<List<Publisher>> SearchPublishersAsync(string? keyword);
    }
}
