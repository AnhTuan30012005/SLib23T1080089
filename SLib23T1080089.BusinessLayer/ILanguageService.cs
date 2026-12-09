using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Giao diện định nghĩa các nghiệp vụ điều phối, kiểm tra và xử lý dữ liệu ngôn ngữ sách (Languages).
    /// </summary>
    public interface ILanguageService
    {
        /// <summary>
        /// Lấy toàn bộ danh sách ngôn ngữ trong hệ thống.
        /// </summary>
        /// <returns>Danh sách chứa tất cả ngôn ngữ</returns>
        Task<List<Language>> GetAllLanguagesAsync();

        /// <summary>
        /// Lấy thông tin chi tiết của một ngôn ngữ theo mã định danh (Id).
        /// </summary>
        /// <param name="languageId">Mã định danh ngôn ngữ (phải > 0)</param>
        /// <returns>Đối tượng Language</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy ngôn ngữ tương ứng trong CSDL</exception>
        Task<Language> GetLanguageByIdAsync(int languageId);

        /// <summary>
        /// Lấy thông tin ngôn ngữ theo mã ký hiệu chuẩn (ví dụ: 'vi', 'en', 'fr').
        /// </summary>
        /// <param name="languageCode">Mã ký hiệu chuẩn ngôn ngữ</param>
        /// <returns>Đối tượng Language hoặc null nếu không tồn tại</returns>
        Task<Language?> GetLanguageByCodeAsync(string languageCode);

        /// <summary>
        /// Thêm mới một ngôn ngữ vào hệ thống sau khi đã kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="language">Đối tượng ngôn ngữ cần thêm mới</param>
        /// <returns>Mã ngôn ngữ vừa được tạo mới trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng ngôn ngữ truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi thông tin ngôn ngữ không hợp lệ hoặc mã ngôn ngữ đã tồn tại</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc ghi dữ liệu vào CSDL thất bại</exception>
        Task<int> AddLanguageAsync(Language language);

        /// <summary>
        /// Cập nhật thông tin ngôn ngữ đã tồn tại sau khi kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="language">Đối tượng ngôn ngữ chứa thông tin cập nhật (LanguageId > 0)</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng ngôn ngữ truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ hoặc thông tin cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy ngôn ngữ tương ứng để cập nhật</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi việc cập nhật dữ liệu vào CSDL thất bại</exception>
        Task<bool> UpdateLanguageAsync(Language language);

        /// <summary>
        /// Xóa một ngôn ngữ khỏi hệ thống sau khi kiểm tra ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="languageId">Mã định danh ngôn ngữ cần xóa (phải > 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi ngôn ngữ không tồn tại trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi ngôn ngữ đang có sách liên kết trong hệ thống</exception>
        Task<bool> DeleteLanguageAsync(int languageId);

        /// <summary>
        /// Kiểm tra xem ngôn ngữ có đang được liên kết với bất kỳ đầu sách nào hay không.
        /// </summary>
        /// <param name="languageId">Mã định danh ngôn ngữ cần kiểm tra (phải > 0)</param>
        /// <returns>True nếu đang có sách liên kết, ngược lại False</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        Task<bool> InUseAsync(int languageId);

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt / vô hiệu hóa) của ngôn ngữ (xóa mềm).
        /// </summary>
        /// <param name="languageId">Mã ngôn ngữ cần đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu đổi trạng thái thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy ngôn ngữ</exception>
        Task<bool> ChangeStatusAsync(int languageId, bool isActive);

        /// <summary>
        /// Tìm kiếm ngôn ngữ theo từ khóa trong mã hoặc tên.
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm (có thể null hoặc rỗng)</param>
        /// <returns>Danh sách ngôn ngữ khớp với từ khóa</returns>
        Task<List<Language>> SearchLanguagesAsync(string? keyword);
    }
}
