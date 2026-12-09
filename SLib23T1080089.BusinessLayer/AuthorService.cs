using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Lớp cung cấp các dịch vụ nghiệp vụ, kiểm tra tính hợp lệ dữ liệu và điều phối các thao tác liên quan đến Tác giả (Author).
    /// Tuân thủ nguyên tắc ném ngoại lệ (throw Exception) khi phát sinh lỗi dữ liệu hoặc vi phạm quy tắc nghiệp vụ.
    /// </summary>
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        /// <summary>
        /// Khởi tạo một đối tượng AuthorService mới với repository tác giả được cung cấp (Dependency Injection).
        /// </summary>
        /// <param name="authorRepository">Đối tượng IAuthorRepository (hoặc IAuthorsRepository) xử lý dữ liệu tác giả</param>
        /// <exception cref="ArgumentNullException">Bắn ra khi authorRepository truyền vào là null</exception>
        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository ?? throw new ArgumentNullException(nameof(authorRepository), "Repository tác giả không được phép null.");
        }

        #region Các phương thức nghiệp vụ chính

        /// <summary>
        /// Lấy danh sách tất cả các tác giả có trong cơ sở dữ liệu.
        /// </summary>
        /// <returns>Danh sách chứa tất cả các thực thể Author</returns>
        public async Task<List<Author>> GetAllAuthorsAsync()
        {
            var list = await _authorRepository.ListAsync();
            return list ?? new List<Author>();
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một tác giả theo mã định danh (Id).
        /// </summary>
        /// <param name="authorId">Mã định danh tác giả (phải lớn hơn 0)</param>
        /// <returns>Đối tượng Author tìm thấy</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy tác giả với mã định danh tương ứng trong CSDL</exception>
        public async Task<Author> GetAuthorByIdAsync(int authorId)
        {
            if (authorId <= 0)
            {
                throw new ArgumentException("Mã tác giả không hợp lệ. Mã tác giả phải lớn hơn 0.", nameof(authorId));
            }

            var author = await _authorRepository.GetAsync(authorId);
            if (author == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy tác giả có mã Id = {authorId} trong hệ thống.");
            }

            return author;
        }

        /// <summary>
        /// Thêm mới một tác giả vào cơ sở dữ liệu sau khi kiểm tra tính hợp lệ của dữ liệu đầu vào.
        /// </summary>
        /// <param name="author">Thực thể Author chứa thông tin cần thêm mới</param>
        /// <returns>Mã AuthorId tự tăng vừa được sinh ra trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng tác giả truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi dữ liệu tác giả không thỏa mãn các điều kiện nghiệp vụ</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thao tác ghi nhận dữ liệu vào CSDL thất bại</exception>
        public async Task<int> AddAuthorAsync(Author author)
        {
            if (author == null)
            {
                throw new ArgumentNullException(nameof(author), "Dữ liệu tác giả thêm mới không được phép null.");
            }

            // Kiểm tra và chuẩn hóa dữ liệu tác giả
            ValidateAndNormalizeAuthor(author);

            var newId = await _authorRepository.AddAsync(author);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới tác giả thất bại trong cơ sở dữ liệu. Không nhận được mã định danh sinh ra.");
            }

            author.AuthorId = newId;
            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin tác giả đã tồn tại sau khi kiểm tra sự tồn tại và tính hợp lệ của dữ liệu.
        /// </summary>
        /// <param name="author">Thực thể Author chứa thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng tác giả truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả hoặc dữ liệu cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy tác giả tương ứng trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thao tác cập nhật trong CSDL thất bại</exception>
        public async Task<bool> UpdateAuthorAsync(Author author)
        {
            if (author == null)
            {
                throw new ArgumentNullException(nameof(author), "Dữ liệu tác giả cập nhật không được phép null.");
            }

            if (author.AuthorId <= 0)
            {
                throw new ArgumentException("Mã tác giả cần cập nhật không hợp lệ. Mã tác giả phải lớn hơn 0.", nameof(author.AuthorId));
            }

            // Kiểm tra sự tồn tại của tác giả trước khi cập nhật
            var existing = await _authorRepository.GetAsync(author.AuthorId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy tác giả có mã Id = {author.AuthorId} để cập nhật.");
            }

            // Kiểm tra và chuẩn hóa dữ liệu tác giả
            ValidateAndNormalizeAuthor(author);

            var success = await _authorRepository.UpdateAsync(author);
            if (!success)
            {
                throw new InvalidOperationException($"Cập nhật thông tin tác giả có mã Id = {author.AuthorId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Xóa một tác giả khỏi cơ sở dữ liệu sau khi kiểm tra sự tồn tại và ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="authorId">Mã định danh tác giả cần xóa (phải lớn hơn 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy tác giả cần xóa trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi tác giả đang có sách liên kết trong hệ thống hoặc thao tác xóa thất bại</exception>
        public async Task<bool> DeleteAuthorAsync(int authorId)
        {
            if (authorId <= 0)
            {
                throw new ArgumentException("Mã tác giả cần xóa không hợp lệ. Mã tác giả phải lớn hơn 0.", nameof(authorId));
            }

            // Kiểm tra sự tồn tại của tác giả
            var existing = await _authorRepository.GetAsync(authorId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy tác giả có mã Id = {authorId} để xóa.");
            }

            // Kiểm tra ràng buộc tham chiếu: Nếu tác giả đang có sách ở bảng BookAuthors thì không được xóa cứng
            var inUse = await _authorRepository.InUseAsync(authorId);
            if (inUse)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa tác giả '{existing.AuthorName}' (Mã: {authorId}) vì hiện đang có sách trong thư viện liên kết với tác giả này! " +
                    "Vui lòng xóa các liên kết sách trước, hoặc chuyển trạng thái sang vô hiệu hóa (IsActive = false).");
            }

            var success = await _authorRepository.DeleteAsync(authorId);
            if (!success)
            {
                throw new InvalidOperationException($"Xóa tác giả có mã Id = {authorId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra xem tác giả có đang được liên kết với bất kỳ đầu sách nào trong hệ thống hay không.
        /// </summary>
        /// <param name="authorId">Mã định danh tác giả cần kiểm tra (phải lớn hơn 0)</param>
        /// <returns>True nếu đang có sách liên kết, ngược lại False</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ</exception>
        public async Task<bool> InUseAsync(int authorId)
        {
            if (authorId <= 0)
            {
                throw new ArgumentException("Mã tác giả không hợp lệ. Mã tác giả phải lớn hơn 0.", nameof(authorId));
            }

            return await _authorRepository.InUseAsync(authorId);
        }

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt hoặc ngừng hoạt động - xóa mềm) của tác giả.
        /// </summary>
        /// <param name="authorId">Mã định danh tác giả cần thay đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu cập nhật trạng thái thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã tác giả không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy tác giả tương ứng</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi cập nhật trạng thái thất bại</exception>
        public async Task<bool> ChangeStatusAsync(int authorId, bool isActive)
        {
            if (authorId <= 0)
            {
                throw new ArgumentException("Mã tác giả không hợp lệ. Mã tác giả phải lớn hơn 0.", nameof(authorId));
            }

            var author = await _authorRepository.GetAsync(authorId);
            if (author == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy tác giả có mã Id = {authorId} để thay đổi trạng thái.");
            }

            author.IsActive = isActive;
            var success = await _authorRepository.UpdateAsync(author);
            if (!success)
            {
                throw new InvalidOperationException($"Thay đổi trạng thái tác giả có mã Id = {authorId} thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Tìm kiếm danh sách tác giả theo từ khóa trong tên hoặc tiểu sử.
        /// </summary>
        /// <param name="keyword">Từ khóa cần tìm kiếm (không bắt buộc)</param>
        /// <returns>Danh sách tác giả khớp với từ khóa tìm kiếm</returns>
        public async Task<List<Author>> SearchAuthorsAsync(string? keyword)
        {
            var allAuthors = await _authorRepository.ListAsync();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return allAuthors;
            }

            var trimmedKeyword = keyword.Trim();
            return allAuthors
                .Where(a => (!string.IsNullOrEmpty(a.AuthorName) && a.AuthorName.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(a.Biography) && a.Biography.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        #endregion

        #region Các phương thức tương thích tiện ích (Aliases)

        /// <summary>
        /// Phương thức tiện ích tương đương GetAllAuthorsAsync(): Lấy toàn bộ danh sách tác giả.
        /// </summary>
        public Task<List<Author>> ListAsync() => GetAllAuthorsAsync();

        /// <summary>
        /// Phương thức tiện ích tương đương GetAuthorByIdAsync(): Lấy thông tin tác giả theo Id.
        /// </summary>
        public Task<Author> GetAsync(int id) => GetAuthorByIdAsync(id);

        /// <summary>
        /// Phương thức tiện ích tương đương AddAuthorAsync(): Bổ sung một tác giả mới.
        /// </summary>
        public Task<int> AddAsync(Author data) => AddAuthorAsync(data);

        /// <summary>
        /// Phương thức tiện ích tương đương UpdateAuthorAsync(): Cập nhật thông tin tác giả.
        /// </summary>
        public Task<bool> UpdateAsync(Author data) => UpdateAuthorAsync(data);

        /// <summary>
        /// Phương thức tiện ích tương đương DeleteAuthorAsync(): Xóa tác giả theo Id.
        /// </summary>
        public Task<bool> DeleteAsync(int id) => DeleteAuthorAsync(id);

        #endregion

        #region Phương thức kiểm tra dữ liệu nội bộ (Validation)

        /// <summary>
        /// Kiểm tra tính hợp lệ dữ liệu của thực thể Author và chuẩn hóa khoảng trắng chuỗi.
        /// </summary>
        /// <param name="author">Đối tượng tác giả cần kiểm tra</param>
        /// <exception cref="ArgumentException">Bắn ra khi dữ liệu tác giả vi phạm các ràng buộc nghiệp vụ</exception>
        private static void ValidateAndNormalizeAuthor(Author author)
        {
            // 1. Kiểm tra họ tên tác giả
            if (string.IsNullOrWhiteSpace(author.AuthorName))
            {
                throw new ArgumentException("Tên tác giả không được để trống hoặc chỉ chứa khoảng trắng.", nameof(author.AuthorName));
            }

            author.AuthorName = author.AuthorName.Trim();
            if (author.AuthorName.Length > 200)
            {
                throw new ArgumentException("Tên tác giả không được vượt quá 200 ký tự.", nameof(author.AuthorName));
            }

            // 2. Chuẩn hóa tiểu sử nếu có
            if (!string.IsNullOrWhiteSpace(author.Biography))
            {
                author.Biography = author.Biography.Trim();
            }
            else
            {
                author.Biography = null;
            }

            // 3. Kiểm tra ngày sinh
            if (author.BirthDate.HasValue && author.BirthDate.Value > DateTime.Today)
            {
                throw new ArgumentException($"Ngày sinh của tác giả ({author.BirthDate.Value:dd/MM/yyyy}) không thể lớn hơn ngày hiện tại.", nameof(author.BirthDate));
            }

            // 4. Kiểm tra ngày mất
            if (author.DeathDate.HasValue && author.DeathDate.Value > DateTime.Today)
            {
                throw new ArgumentException($"Ngày mất của tác giả ({author.DeathDate.Value:dd/MM/yyyy}) không thể lớn hơn ngày hiện tại.", nameof(author.DeathDate));
            }

            // 5. Kiểm tra ràng buộc giữa ngày sinh và ngày mất (CK_Authors_Dates)
            if (author.BirthDate.HasValue && author.DeathDate.HasValue && author.DeathDate.Value < author.BirthDate.Value)
            {
                throw new ArgumentException(
                    $"Ngày mất ({author.DeathDate.Value:dd/MM/yyyy}) phải lớn hơn hoặc bằng ngày sinh ({author.BirthDate.Value:dd/MM/yyyy}) của tác giả.",
                    nameof(author.DeathDate));
            }
        }

        #endregion
    }

    /// <summary>
    /// Lớp kế thừa hỗ trợ tương thích tên gọi số nhiều AuthorsService hoặc cách viết Authorserviece.
    /// </summary>
    public class AuthorsService : AuthorService
    {
        /// <summary>
        /// Khởi tạo AuthorsService kế thừa từ AuthorService.
        /// </summary>
        /// <param name="authorRepository">Đối tượng IAuthorRepository</param>
        public AuthorsService(IAuthorRepository authorRepository) : base(authorRepository)
        {
        }
    }
}
