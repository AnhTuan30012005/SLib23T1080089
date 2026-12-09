using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Lớp cung cấp các dịch vụ nghiệp vụ, kiểm tra tính hợp lệ dữ liệu và điều phối các thao tác liên quan đến Ngôn ngữ (Language).
    /// Tuân thủ nguyên tắc ném ngoại lệ (throw Exception) khi phát sinh lỗi dữ liệu hoặc vi phạm quy tắc nghiệp vụ.
    /// </summary>
    public class LanguageService : ILanguageService
    {
        private readonly ILanguageDAL _languageRepository;

        /// <summary>
        /// Khởi tạo LanguageService với repository ngôn ngữ được cung cấp qua Dependency Injection.
        /// </summary>
        /// <param name="languageRepository">Đối tượng ILanguageDAL hoặc ILanguageRepository xử lý dữ liệu ngôn ngữ</param>
        /// <exception cref="ArgumentNullException">Bắn ra khi languageRepository truyền vào là null</exception>
        public LanguageService(ILanguageDAL languageRepository)
        {
            _languageRepository = languageRepository ?? throw new ArgumentNullException(nameof(languageRepository), "Repository ngôn ngữ không được phép null.");
        }

        #region Các phương thức nghiệp vụ chính

        /// <summary>
        /// Lấy danh sách tất cả các ngôn ngữ có trong cơ sở dữ liệu.
        /// </summary>
        /// <returns>Danh sách chứa tất cả các thực thể Language</returns>
        public async Task<List<Language>> GetAllLanguagesAsync()
        {
            var list = await _languageRepository.ListAsync();
            return list ?? new List<Language>();
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một ngôn ngữ theo mã định danh (Id).
        /// </summary>
        /// <param name="languageId">Mã định danh ngôn ngữ (phải lớn hơn 0)</param>
        /// <returns>Đối tượng Language tìm thấy</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy ngôn ngữ với mã tương ứng trong CSDL</exception>
        public async Task<Language> GetLanguageByIdAsync(int languageId)
        {
            if (languageId <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ không hợp lệ. Mã ngôn ngữ phải lớn hơn 0.", nameof(languageId));
            }

            var language = await _languageRepository.GetAsync(languageId);
            if (language == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy ngôn ngữ có mã Id = {languageId} trong hệ thống.");
            }

            return language;
        }

        /// <summary>
        /// Lấy thông tin ngôn ngữ theo mã ký hiệu chuẩn (ví dụ: 'vi', 'en', 'fr').
        /// </summary>
        public async Task<Language?> GetLanguageByCodeAsync(string languageCode)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
            {
                return null;
            }

            var trimmed = languageCode.Trim();
            var all = await _languageRepository.ListAsync();
            return all.FirstOrDefault(l => l.LanguageCode.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Thêm mới một ngôn ngữ vào cơ sở dữ liệu sau khi kiểm tra tính hợp lệ của dữ liệu đầu vào.
        /// </summary>
        /// <param name="language">Thực thể Language chứa thông tin cần thêm mới</param>
        /// <returns>Mã LanguageId tự tăng vừa được sinh ra trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng ngôn ngữ truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi dữ liệu ngôn ngữ không hợp lệ hoặc mã code bị trùng</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thao tác ghi nhận dữ liệu vào CSDL thất bại</exception>
        public async Task<int> AddLanguageAsync(Language language)
        {
            if (language == null)
            {
                throw new ArgumentNullException(nameof(language), "Dữ liệu ngôn ngữ thêm mới không được phép null.");
            }

            await ValidateAndNormalizeLanguageAsync(language, isNew: true);

            var newId = await _languageRepository.AddAsync(language);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới ngôn ngữ thất bại trong cơ sở dữ liệu. Không nhận được mã định danh sinh ra.");
            }

            language.LanguageId = newId;
            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin ngôn ngữ đã tồn tại sau khi kiểm tra sự tồn tại và tính hợp lệ của dữ liệu.
        /// </summary>
        /// <param name="language">Thực thể Language chứa thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng ngôn ngữ truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ hoặc dữ liệu cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy ngôn ngữ tương ứng trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thao tác cập nhật trong CSDL thất bại</exception>
        public async Task<bool> UpdateLanguageAsync(Language language)
        {
            if (language == null)
            {
                throw new ArgumentNullException(nameof(language), "Dữ liệu ngôn ngữ cập nhật không được phép null.");
            }

            if (language.LanguageId <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ cần cập nhật không hợp lệ. Mã ngôn ngữ phải lớn hơn 0.", nameof(language.LanguageId));
            }

            var existing = await _languageRepository.GetAsync(language.LanguageId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy ngôn ngữ có mã Id = {language.LanguageId} để cập nhật.");
            }

            await ValidateAndNormalizeLanguageAsync(language, isNew: false);

            var success = await _languageRepository.UpdateAsync(language);
            if (!success)
            {
                throw new InvalidOperationException($"Cập nhật thông tin ngôn ngữ có mã Id = {language.LanguageId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Xóa một ngôn ngữ khỏi cơ sở dữ liệu sau khi kiểm tra sự tồn tại và ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="languageId">Mã định danh ngôn ngữ cần xóa (phải lớn hơn 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã ngôn ngữ không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy ngôn ngữ cần xóa trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi ngôn ngữ đang có sách liên kết trong hệ thống</exception>
        public async Task<bool> DeleteLanguageAsync(int languageId)
        {
            if (languageId <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ cần xóa không hợp lệ. Mã ngôn ngữ phải lớn hơn 0.", nameof(languageId));
            }

            var existing = await _languageRepository.GetAsync(languageId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy ngôn ngữ có mã Id = {languageId} để xóa.");
            }

            // Kiểm tra ràng buộc tham chiếu: đang có sách thuộc ngôn ngữ này
            var inUse = await _languageRepository.InUseAsync(languageId);
            if (inUse)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa ngôn ngữ '{existing.LanguageName}' (Mã: {languageId}) vì hiện đang có sách trong thư viện liên kết với ngôn ngữ này! " +
                    "Vui lòng chuyển đổi ngôn ngữ của các đầu sách trước, hoặc chuyển trạng thái sang ngừng dùng (IsActive = false).");
            }

            var success = await _languageRepository.DeleteAsync(languageId);
            if (!success)
            {
                throw new InvalidOperationException($"Xóa ngôn ngữ có mã Id = {languageId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra xem ngôn ngữ có đang được liên kết với bất kỳ đầu sách nào trong hệ thống hay không.
        /// </summary>
        public async Task<bool> InUseAsync(int languageId)
        {
            if (languageId <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ không hợp lệ. Mã ngôn ngữ phải lớn hơn 0.", nameof(languageId));
            }

            return await _languageRepository.InUseAsync(languageId);
        }

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt hoặc ngừng hoạt động - xóa mềm) của ngôn ngữ.
        /// </summary>
        public async Task<bool> ChangeStatusAsync(int languageId, bool isActive)
        {
            if (languageId <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ không hợp lệ. Mã ngôn ngữ phải lớn hơn 0.", nameof(languageId));
            }

            var language = await _languageRepository.GetAsync(languageId);
            if (language == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy ngôn ngữ có mã Id = {languageId} để thay đổi trạng thái.");
            }

            language.IsActive = isActive;
            var success = await _languageRepository.UpdateAsync(language);
            if (!success)
            {
                throw new InvalidOperationException($"Thay đổi trạng thái ngôn ngữ có mã Id = {languageId} thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Tìm kiếm danh sách ngôn ngữ theo từ khóa trong mã hoặc tên ngôn ngữ.
        /// </summary>
        public async Task<List<Language>> SearchLanguagesAsync(string? keyword)
        {
            var all = await _languageRepository.ListAsync();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return all;
            }

            var trimmedKeyword = keyword.Trim();
            return all
                .Where(l => (!string.IsNullOrEmpty(l.LanguageName) && l.LanguageName.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(l.LanguageCode) && l.LanguageCode.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        #endregion

        #region Các phương thức tương thích tiện ích (Aliases)

        public Task<List<Language>> ListAsync() => GetAllLanguagesAsync();
        public Task<Language> GetAsync(int id) => GetLanguageByIdAsync(id);
        public Task<int> AddAsync(Language data) => AddLanguageAsync(data);
        public Task<bool> UpdateAsync(Language data) => UpdateLanguageAsync(data);
        public Task<bool> DeleteAsync(int id) => DeleteLanguageAsync(id);

        #endregion

        #region Phương thức kiểm tra dữ liệu nội bộ (Validation)

        private async Task ValidateAndNormalizeLanguageAsync(Language language, bool isNew)
        {
            // 1. Kiểm tra mã ngôn ngữ (LanguageCode)
            if (string.IsNullOrWhiteSpace(language.LanguageCode))
            {
                throw new ArgumentException("Mã ký hiệu ngôn ngữ không được để trống hoặc chỉ chứa khoảng trắng.", nameof(language.LanguageCode));
            }

            language.LanguageCode = language.LanguageCode.Trim();
            if (language.LanguageCode.Length > 10)
            {
                throw new ArgumentException("Mã ký hiệu ngôn ngữ không được vượt quá 10 ký tự.", nameof(language.LanguageCode));
            }

            // 2. Kiểm tra tên ngôn ngữ (LanguageName)
            if (string.IsNullOrWhiteSpace(language.LanguageName))
            {
                throw new ArgumentException("Tên ngôn ngữ không được để trống hoặc chỉ chứa khoảng trắng.", nameof(language.LanguageName));
            }

            language.LanguageName = language.LanguageName.Trim();
            if (language.LanguageName.Length > 100)
            {
                throw new ArgumentException("Tên ngôn ngữ không được vượt quá 100 ký tự.", nameof(language.LanguageName));
            }

            // 3. Kiểm tra tính duy nhất của LanguageCode (UQ_Languages_Code)
            var all = await _languageRepository.ListAsync();
            var duplicate = all.FirstOrDefault(l =>
                l.LanguageCode.Equals(language.LanguageCode, StringComparison.OrdinalIgnoreCase) &&
                (isNew || l.LanguageId != language.LanguageId));

            if (duplicate != null)
            {
                throw new ArgumentException($"Mã ngôn ngữ '{language.LanguageCode}' đã tồn tại trong hệ thống (trùng với ngôn ngữ: '{duplicate.LanguageName}').", nameof(language.LanguageCode));
            }
        }

        #endregion
    }

    /// <summary>
    /// Lớp kế thừa hỗ trợ tương thích tên gọi số nhiều LanguagesService.
    /// </summary>
    public class LanguagesService : LanguageService
    {
        public LanguagesService(ILanguageDAL languageRepository) : base(languageRepository)
        {
        }
    }
}
