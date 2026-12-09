using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Giao diện định nghĩa các nghiệp vụ điều phối, kiểm tra và xử lý dữ liệu loại bạn đọc và chính sách mượn (MemberTypes).
    /// </summary>
    public interface IMemberTypeService
    {
        /// <summary>
        /// Lấy toàn bộ danh sách loại bạn đọc trong hệ thống.
        /// </summary>
        /// <returns>Danh sách chứa tất cả loại bạn đọc</returns>
        Task<List<MemberType>> GetAllMemberTypesAsync();

        /// <summary>
        /// Lấy thông tin chi tiết của một loại bạn đọc theo mã định danh (Id).
        /// </summary>
        /// <param name="memberTypeId">Mã định danh loại bạn đọc (phải > 0)</param>
        /// <returns>Đối tượng MemberType</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã loại bạn đọc không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy loại bạn đọc tương ứng trong CSDL</exception>
        Task<MemberType> GetMemberTypeByIdAsync(int memberTypeId);

        /// <summary>
        /// Thêm mới một loại bạn đọc vào hệ thống sau khi đã kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="memberType">Đối tượng loại bạn đọc cần thêm mới</param>
        /// <returns>Mã loại bạn đọc vừa được tạo mới trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng loại bạn đọc truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi thông tin loại bạn đọc không hợp lệ hoặc tên loại bị trùng</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc ghi dữ liệu vào CSDL thất bại</exception>
        Task<int> AddMemberTypeAsync(MemberType memberType);

        /// <summary>
        /// Cập nhật thông tin loại bạn đọc đã tồn tại sau khi kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="memberType">Đối tượng loại bạn đọc chứa thông tin cập nhật (MemberTypeId > 0)</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng loại bạn đọc truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã loại bạn đọc hoặc thông tin cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy loại bạn đọc tương ứng để cập nhật</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc cập nhật dữ liệu vào CSDL thất bại</exception>
        Task<bool> UpdateMemberTypeAsync(MemberType memberType);

        /// <summary>
        /// Xóa một loại bạn đọc khỏi hệ thống sau khi kiểm tra ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="memberTypeId">Mã định danh loại bạn đọc cần xóa (phải > 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã loại bạn đọc không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi loại bạn đọc không tồn tại trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi loại bạn đọc đang được áp dụng cho bạn đọc trong hệ thống</exception>
        Task<bool> DeleteMemberTypeAsync(int memberTypeId);

        /// <summary>
        /// Kiểm tra xem loại bạn đọc có đang được áp dụng cho độc giả nào trong hệ thống hay không.
        /// </summary>
        /// <param name="memberTypeId">Mã định danh loại bạn đọc cần kiểm tra (phải > 0)</param>
        /// <returns>True nếu đang có bạn đọc liên kết, ngược lại False</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã loại bạn đọc không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        Task<bool> InUseAsync(int memberTypeId);

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt / vô hiệu hóa) của loại bạn đọc (xóa mềm).
        /// </summary>
        /// <param name="memberTypeId">Mã loại bạn đọc cần đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu đổi trạng thái thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã loại bạn đọc không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy loại bạn đọc</exception>
        Task<bool> ChangeStatusAsync(int memberTypeId, bool isActive);

        /// <summary>
        /// Tìm kiếm loại bạn đọc theo từ khóa trong tên loại.
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm (có thể null hoặc rỗng)</param>
        /// <returns>Danh sách loại bạn đọc khớp với từ khóa</returns>
        Task<List<MemberType>> SearchMemberTypesAsync(string? keyword);
    }
}
