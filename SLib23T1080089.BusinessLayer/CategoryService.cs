using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Lớp cung cấp các dịch vụ nghiệp vụ, kiểm tra tính hợp lệ dữ liệu và điều phối các thao tác liên quan đến Thể loại (Category).
    /// Tuân thủ nguyên tắc ném ngoại lệ (throw Exception) khi phát sinh lỗi dữ liệu hoặc vi phạm quy tắc nghiệp vụ.
    /// </summary>
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryDAL _categoryRepository;

        /// <summary>
        /// Khởi tạo CategoryService với repository thể loại được cung cấp qua Dependency Injection.
        /// </summary>
        /// <param name="categoryRepository">Đối tượng ICategoryDAL hoặc ICategoryRepository xử lý dữ liệu thể loại</param>
        /// <exception cref="ArgumentNullException">Bắn ra khi categoryRepository truyền vào là null</exception>
        public CategoryService(ICategoryDAL categoryRepository)
        {
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository), "Repository thể loại không được phép null.");
        }

        #region Các phương thức nghiệp vụ chính

        /// <summary>
        /// Lấy danh sách tất cả các thể loại có trong cơ sở dữ liệu.
        /// </summary>
        /// <returns>Danh sách chứa tất cả các thực thể Category</returns>
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var list = await _categoryRepository.ListAsync();
            return list ?? new List<Category>();
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một thể loại theo mã định danh (Id).
        /// </summary>
        /// <param name="categoryId">Mã định danh thể loại (phải lớn hơn 0)</param>
        /// <returns>Đối tượng Category tìm thấy</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại không hợp lệ (nhỏ hơn hoặc bằng 0)</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy thể loại với mã tương ứng trong CSDL</exception>
        public async Task<Category> GetCategoryByIdAsync(int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentException("Mã thể loại không hợp lệ. Mã thể loại phải lớn hơn 0.", nameof(categoryId));
            }

            var category = await _categoryRepository.GetAsync(categoryId);
            if (category == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy thể loại có mã Id = {categoryId} trong hệ thống.");
            }

            return category;
        }

        /// <summary>
        /// Thêm mới một thể loại vào cơ sở dữ liệu sau khi kiểm tra tính hợp lệ của dữ liệu đầu vào.
        /// </summary>
        /// <param name="category">Thực thể Category chứa thông tin cần thêm mới</param>
        /// <returns>Mã CategoryId tự tăng vừa được sinh ra trong CSDL</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng thể loại truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi dữ liệu thể loại không thỏa mãn các điều kiện nghiệp vụ</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thao tác ghi nhận dữ liệu vào CSDL thất bại</exception>
        public async Task<int> AddCategoryAsync(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Dữ liệu thể loại thêm mới không được phép null.");
            }

            // Kiểm tra và chuẩn hóa dữ liệu thể loại
            await ValidateAndNormalizeCategoryAsync(category, isNew: true);

            var newId = await _categoryRepository.AddAsync(category);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới thể loại thất bại trong cơ sở dữ liệu. Không nhận được mã định danh sinh ra.");
            }

            category.CategoryId = newId;
            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin thể loại đã tồn tại sau khi kiểm tra sự tồn tại và tính hợp lệ của dữ liệu.
        /// </summary>
        /// <param name="category">Thực thể Category chứa thông tin mới cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        /// <exception cref="ArgumentNullException">Bắn ra khi đối tượng thể loại truyền vào là null</exception>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại hoặc dữ liệu cập nhật không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy thể loại tương ứng trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thao tác cập nhật trong CSDL thất bại</exception>
        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Dữ liệu thể loại cập nhật không được phép null.");
            }

            if (category.CategoryId <= 0)
            {
                throw new ArgumentException("Mã thể loại cần cập nhật không hợp lệ. Mã thể loại phải lớn hơn 0.", nameof(category.CategoryId));
            }

            // Kiểm tra sự tồn tại của thể loại trước khi cập nhật
            var existing = await _categoryRepository.GetAsync(category.CategoryId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy thể loại có mã Id = {category.CategoryId} để cập nhật.");
            }

            // Kiểm tra và chuẩn hóa dữ liệu thể loại
            await ValidateAndNormalizeCategoryAsync(category, isNew: false);

            var success = await _categoryRepository.UpdateAsync(category);
            if (!success)
            {
                throw new InvalidOperationException($"Cập nhật thông tin thể loại có mã Id = {category.CategoryId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Xóa một thể loại khỏi cơ sở dữ liệu sau khi kiểm tra sự tồn tại và ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        /// <param name="categoryId">Mã định danh thể loại cần xóa (phải lớn hơn 0)</param>
        /// <returns>True nếu xóa thành công</returns>
        /// <exception cref="ArgumentException">Bắn ra khi mã thể loại không hợp lệ</exception>
        /// <exception cref="KeyNotFoundException">Bắn ra khi không tìm thấy thể loại cần xóa trong CSDL</exception>
        /// <exception cref="InvalidOperationException">Bắn ra khi thể loại đang có sách liên kết hoặc có thể loại con</exception>
        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentException("Mã thể loại cần xóa không hợp lệ. Mã thể loại phải lớn hơn 0.", nameof(categoryId));
            }

            var existing = await _categoryRepository.GetAsync(categoryId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy thể loại có mã Id = {categoryId} để xóa.");
            }

            // Kiểm tra ràng buộc tham chiếu: đang có sách thuộc thể loại hoặc đang có thể loại con
            var inUse = await _categoryRepository.InUseAsync(categoryId);
            if (inUse)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa thể loại '{existing.CategoryName}' (Mã: {categoryId}) vì hiện đang có sách thuộc thể loại này hoặc đang có các thể loại con trực thuộc! " +
                    "Vui lòng chuyển các liên kết sách/thể loại con trước, hoặc chuyển trạng thái sang ngừng dùng (IsActive = false).");
            }

            var success = await _categoryRepository.DeleteAsync(categoryId);
            if (!success)
            {
                throw new InvalidOperationException($"Xóa thể loại có mã Id = {categoryId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra xem thể loại có đang được liên kết với sách hoặc có thể loại con hay không.
        /// </summary>
        /// <param name="categoryId">Mã định danh thể loại cần kiểm tra</param>
        /// <returns>True nếu đang có dữ liệu liên kết, ngược lại False</returns>
        public async Task<bool> InUseAsync(int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentException("Mã thể loại không hợp lệ. Mã thể loại phải lớn hơn 0.", nameof(categoryId));
            }

            return await _categoryRepository.InUseAsync(categoryId);
        }

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt hoặc ngừng hoạt động - xóa mềm) của thể loại.
        /// </summary>
        /// <param name="categoryId">Mã định danh thể loại cần thay đổi trạng thái</param>
        /// <param name="isActive">Trạng thái hoạt động mới</param>
        /// <returns>True nếu cập nhật trạng thái thành công</returns>
        public async Task<bool> ChangeStatusAsync(int categoryId, bool isActive)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentException("Mã thể loại không hợp lệ. Mã thể loại phải lớn hơn 0.", nameof(categoryId));
            }

            var category = await _categoryRepository.GetAsync(categoryId);
            if (category == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy thể loại có mã Id = {categoryId} để thay đổi trạng thái.");
            }

            category.IsActive = isActive;
            var success = await _categoryRepository.UpdateAsync(category);
            if (!success)
            {
                throw new InvalidOperationException($"Thay đổi trạng thái thể loại có mã Id = {categoryId} thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Tìm kiếm danh sách thể loại theo từ khóa trong tên hoặc mô tả.
        /// </summary>
        /// <param name="keyword">Từ khóa cần tìm kiếm</param>
        /// <returns>Danh sách thể loại khớp với từ khóa tìm kiếm</returns>
        public async Task<List<Category>> SearchCategoriesAsync(string? keyword)
        {
            var allCategories = await _categoryRepository.ListAsync();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return allCategories;
            }

            var trimmedKeyword = keyword.Trim();
            return allCategories
                .Where(c => (!string.IsNullOrEmpty(c.CategoryName) && c.CategoryName.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(c.Description) && c.Description.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        /// <summary>
        /// Lấy danh sách các thể loại gốc cao nhất (ParentCategoryId là null).
        /// </summary>
        public async Task<List<Category>> GetRootCategoriesAsync()
        {
            var allCategories = await _categoryRepository.ListAsync();
            return allCategories.Where(c => !c.ParentCategoryId.HasValue).ToList();
        }

        /// <summary>
        /// Lấy danh sách các thể loại con trực tiếp thuộc một thể loại cha.
        /// </summary>
        public async Task<List<Category>> GetSubCategoriesAsync(int parentCategoryId)
        {
            if (parentCategoryId <= 0)
            {
                throw new ArgumentException("Mã thể loại cha phải lớn hơn 0.", nameof(parentCategoryId));
            }

            var allCategories = await _categoryRepository.ListAsync();
            return allCategories.Where(c => c.ParentCategoryId == parentCategoryId).ToList();
        }

        #endregion

        #region Các phương thức tương thích tiện ích (Aliases)

        /// <summary>
        /// Phương thức tiện ích tương đương GetAllCategoriesAsync().
        /// </summary>
        public Task<List<Category>> ListAsync() => GetAllCategoriesAsync();

        /// <summary>
        /// Phương thức tiện ích tương đương GetCategoryByIdAsync().
        /// </summary>
        public Task<Category> GetAsync(int id) => GetCategoryByIdAsync(id);

        /// <summary>
        /// Phương thức tiện ích tương đương AddCategoryAsync().
        /// </summary>
        public Task<int> AddAsync(Category data) => AddCategoryAsync(data);

        /// <summary>
        /// Phương thức tiện ích tương đương UpdateCategoryAsync().
        /// </summary>
        public Task<bool> UpdateAsync(Category data) => UpdateCategoryAsync(data);

        /// <summary>
        /// Phương thức tiện ích tương đương DeleteCategoryAsync().
        /// </summary>
        public Task<bool> DeleteAsync(int id) => DeleteCategoryAsync(id);

        #endregion

        #region Phương thức kiểm tra dữ liệu nội bộ (Validation)

        /// <summary>
        /// Kiểm tra tính hợp lệ dữ liệu của thực thể Category và chuẩn hóa khoảng trắng chuỗi.
        /// </summary>
        private async Task ValidateAndNormalizeCategoryAsync(Category category, bool isNew)
        {
            // 1. Kiểm tra tên thể loại
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException("Tên thể loại không được để trống hoặc chỉ chứa khoảng trắng.", nameof(category.CategoryName));
            }

            category.CategoryName = category.CategoryName.Trim();
            if (category.CategoryName.Length > 150)
            {
                throw new ArgumentException("Tên thể loại không được vượt quá 150 ký tự.", nameof(category.CategoryName));
            }

            // 2. Chuẩn hóa mô tả nếu có
            if (!string.IsNullOrWhiteSpace(category.Description))
            {
                category.Description = category.Description.Trim();
                if (category.Description.Length > 500)
                {
                    throw new ArgumentException("Mô tả thể loại không được vượt quá 500 ký tự.", nameof(category.Description));
                }
            }
            else
            {
                category.Description = null;
            }

            // 3. Kiểm tra thể loại cha (ParentCategoryId)
            if (category.ParentCategoryId.HasValue)
            {
                if (category.ParentCategoryId.Value <= 0)
                {
                    throw new ArgumentException("Mã thể loại cha không hợp lệ. Phải lớn hơn 0 hoặc để null nếu là thể loại gốc.", nameof(category.ParentCategoryId));
                }

                if (!isNew && category.ParentCategoryId.Value == category.CategoryId)
                {
                    throw new ArgumentException("Một thể loại không thể chọn chính nó làm thể loại cha (vi phạm ràng buộc CK_Categories_NotOwnParent).", nameof(category.ParentCategoryId));
                }

                // Kiểm tra xem thể loại cha có tồn tại trong CSDL hay không
                var parent = await _categoryRepository.GetAsync(category.ParentCategoryId.Value);
                if (parent == null)
                {
                    throw new ArgumentException($"Thể loại cha với mã Id = {category.ParentCategoryId.Value} không tồn tại trong hệ thống.", nameof(category.ParentCategoryId));
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// Lớp kế thừa hỗ trợ tương thích tên gọi số nhiều CategoriesService.
    /// </summary>
    public class CategoriesService : CategoryService
    {
        public CategoriesService(ICategoryDAL categoryRepository) : base(categoryRepository)
        {
        }
    }
}
