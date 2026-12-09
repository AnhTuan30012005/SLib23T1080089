using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Lớp cung cấp các dịch vụ nghiệp vụ, kiểm tra tính hợp lệ dữ liệu và điều phối các thao tác liên quan đến Loại bạn đọc (MemberType).
    /// Tuân thủ nguyên tắc ném ngoại lệ (throw Exception) khi phát sinh lỗi dữ liệu hoặc vi phạm quy tắc nghiệp vụ.
    /// </summary>
    public class MemberTypeService : IMemberTypeService
    {
        private readonly IMemberTypeDAL _memberTypeRepository;

        /// <summary>
        /// Khởi tạo MemberTypeService với repository loại bạn đọc được cung cấp qua Dependency Injection.
        /// </summary>
        /// <param name="memberTypeRepository">Đối tượng IMemberTypeDAL hoặc IMemberTypeRepository xử lý dữ liệu loại bạn đọc</param>
        /// <exception cref="ArgumentNullException">Bắn ra khi memberTypeRepository truyền vào là null</exception>
        public MemberTypeService(IMemberTypeDAL memberTypeRepository)
        {
            _memberTypeRepository = memberTypeRepository ?? throw new ArgumentNullException(nameof(memberTypeRepository), "Repository loại bạn đọc không được phép null.");
        }

        #region Các phương thức nghiệp vụ chính

        /// <summary>
        /// Lấy danh sách tất cả các loại bạn đọc có trong cơ sở dữ liệu.
        /// </summary>
        public async Task<List<MemberType>> GetAllMemberTypesAsync()
        {
            var list = await _memberTypeRepository.ListAsync();
            return list ?? new List<MemberType>();
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một loại bạn đọc theo mã định danh (Id).
        /// </summary>
        public async Task<MemberType> GetMemberTypeByIdAsync(int memberTypeId)
        {
            if (memberTypeId <= 0)
            {
                throw new ArgumentException("Mã loại bạn đọc không hợp lệ. Mã loại bạn đọc phải lớn hơn 0.", nameof(memberTypeId));
            }

            var memberType = await _memberTypeRepository.GetAsync(memberTypeId);
            if (memberType == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy loại bạn đọc có mã Id = {memberTypeId} trong hệ thống.");
            }

            return memberType;
        }

        /// <summary>
        /// Thêm mới một loại bạn đọc vào cơ sở dữ liệu sau khi kiểm tra tính hợp lệ của dữ liệu đầu vào.
        /// </summary>
        public async Task<int> AddMemberTypeAsync(MemberType memberType)
        {
            if (memberType == null)
            {
                throw new ArgumentNullException(nameof(memberType), "Dữ liệu loại bạn đọc thêm mới không được phép null.");
            }

            await ValidateAndNormalizeMemberTypeAsync(memberType, isNew: true);

            var newId = await _memberTypeRepository.AddAsync(memberType);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới loại bạn đọc thất bại trong cơ sở dữ liệu. Không nhận được mã định danh sinh ra.");
            }

            memberType.MemberTypeId = newId;
            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin loại bạn đọc đã tồn tại sau khi kiểm tra sự tồn tại và tính hợp lệ của dữ liệu.
        /// </summary>
        public async Task<bool> UpdateMemberTypeAsync(MemberType memberType)
        {
            if (memberType == null)
            {
                throw new ArgumentNullException(nameof(memberType), "Dữ liệu loại bạn đọc cập nhật không được phép null.");
            }

            if (memberType.MemberTypeId <= 0)
            {
                throw new ArgumentException("Mã loại bạn đọc cần cập nhật không hợp lệ. Mã loại bạn đọc phải lớn hơn 0.", nameof(memberType.MemberTypeId));
            }

            var existing = await _memberTypeRepository.GetAsync(memberType.MemberTypeId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy loại bạn đọc có mã Id = {memberType.MemberTypeId} để cập nhật.");
            }

            await ValidateAndNormalizeMemberTypeAsync(memberType, isNew: false);

            var success = await _memberTypeRepository.UpdateAsync(memberType);
            if (!success)
            {
                throw new InvalidOperationException($"Cập nhật thông tin loại bạn đọc có mã Id = {memberType.MemberTypeId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Xóa một loại bạn đọc khỏi cơ sở dữ liệu sau khi kiểm tra sự tồn tại và ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        public async Task<bool> DeleteMemberTypeAsync(int memberTypeId)
        {
            if (memberTypeId <= 0)
            {
                throw new ArgumentException("Mã loại bạn đọc cần xóa không hợp lệ. Mã loại bạn đọc phải lớn hơn 0.", nameof(memberTypeId));
            }

            var existing = await _memberTypeRepository.GetAsync(memberTypeId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy loại bạn đọc có mã Id = {memberTypeId} để xóa.");
            }

            // Kiểm tra ràng buộc tham chiếu: đang có bạn đọc được cấp thẻ thuộc loại này
            var inUse = await _memberTypeRepository.InUseAsync(memberTypeId);
            if (inUse)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa loại bạn đọc '{existing.TypeName}' (Mã: {memberTypeId}) vì hiện đang có bạn đọc trong thư viện thuộc loại thẻ này! " +
                    "Vui lòng chuyển loại thẻ của các bạn đọc trước, hoặc chuyển trạng thái sang ngừng áp dụng (IsActive = false).");
            }

            var success = await _memberTypeRepository.DeleteAsync(memberTypeId);
            if (!success)
            {
                throw new InvalidOperationException($"Xóa loại bạn đọc có mã Id = {memberTypeId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra xem loại bạn đọc có đang được áp dụng cho bạn đọc nào hay không.
        /// </summary>
        public async Task<bool> InUseAsync(int memberTypeId)
        {
            if (memberTypeId <= 0)
            {
                throw new ArgumentException("Mã loại bạn đọc không hợp lệ. Mã loại bạn đọc phải lớn hơn 0.", nameof(memberTypeId));
            }

            return await _memberTypeRepository.InUseAsync(memberTypeId);
        }

        /// <summary>
        /// Thay đổi trạng thái hoạt động (áp dụng hoặc ngừng áp dụng - xóa mềm) của loại bạn đọc.
        /// </summary>
        public async Task<bool> ChangeStatusAsync(int memberTypeId, bool isActive)
        {
            if (memberTypeId <= 0)
            {
                throw new ArgumentException("Mã loại bạn đọc không hợp lệ. Mã loại bạn đọc phải lớn hơn 0.", nameof(memberTypeId));
            }

            var memberType = await _memberTypeRepository.GetAsync(memberTypeId);
            if (memberType == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy loại bạn đọc có mã Id = {memberTypeId} để thay đổi trạng thái.");
            }

            memberType.IsActive = isActive;
            var success = await _memberTypeRepository.UpdateAsync(memberType);
            if (!success)
            {
                throw new InvalidOperationException($"Thay đổi trạng thái loại bạn đọc có mã Id = {memberTypeId} thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Tìm kiếm danh sách loại bạn đọc theo từ khóa trong tên loại.
        /// </summary>
        public async Task<List<MemberType>> SearchMemberTypesAsync(string? keyword)
        {
            var all = await _memberTypeRepository.ListAsync();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return all;
            }

            var trimmedKeyword = keyword.Trim();
            return all
                .Where(m => !string.IsNullOrEmpty(m.TypeName) && m.TypeName.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        #endregion

        #region Các phương thức tương thích tiện ích (Aliases)

        public Task<List<MemberType>> ListAsync() => GetAllMemberTypesAsync();
        public Task<MemberType> GetAsync(int id) => GetMemberTypeByIdAsync(id);
        public Task<int> AddAsync(MemberType data) => AddMemberTypeAsync(data);
        public Task<bool> UpdateAsync(MemberType data) => UpdateMemberTypeAsync(data);
        public Task<bool> DeleteAsync(int id) => DeleteMemberTypeAsync(id);

        #endregion

        #region Phương thức kiểm tra dữ liệu nội bộ (Validation)

        private async Task ValidateAndNormalizeMemberTypeAsync(MemberType memberType, bool isNew)
        {
            // 1. Kiểm tra tên loại bạn đọc (TypeName)
            if (string.IsNullOrWhiteSpace(memberType.TypeName))
            {
                throw new ArgumentException("Tên loại bạn đọc không được để trống hoặc chỉ chứa khoảng trắng.", nameof(memberType.TypeName));
            }

            memberType.TypeName = memberType.TypeName.Trim();
            if (memberType.TypeName.Length > 100)
            {
                throw new ArgumentException("Tên loại bạn đọc không được vượt quá 100 ký tự.", nameof(memberType.TypeName));
            }

            // 2. Kiểm tra số sách mượn tối đa (MaxActiveLoans)
            if (memberType.MaxActiveLoans < 0)
            {
                throw new ArgumentException("Số lượng bản sao sách tối đa được mượn cùng lúc không thể là số âm.", nameof(memberType.MaxActiveLoans));
            }

            // 3. Kiểm tra thời hạn mượn (LoanPeriodDays)
            if (memberType.LoanPeriodDays <= 0)
            {
                throw new ArgumentException("Thời hạn mượn sách mặc định (số ngày) phải lớn hơn 0.", nameof(memberType.LoanPeriodDays));
            }

            // 4. Kiểm tra số lần gia hạn tối đa (MaxRenewals)
            if (memberType.MaxRenewals < 0)
            {
                throw new ArgumentException("Số lần tối đa được phép gia hạn thêm không thể là số âm.", nameof(memberType.MaxRenewals));
            }

            // 5. Kiểm tra tính duy nhất của TypeName
            var all = await _memberTypeRepository.ListAsync();
            var duplicate = all.FirstOrDefault(m =>
                m.TypeName.Equals(memberType.TypeName, StringComparison.OrdinalIgnoreCase) &&
                (isNew || m.MemberTypeId != memberType.MemberTypeId));

            if (duplicate != null)
            {
                throw new ArgumentException($"Tên loại bạn đọc '{memberType.TypeName}' đã tồn tại trong hệ thống.", nameof(memberType.TypeName));
            }
        }

        #endregion
    }

    /// <summary>
    /// Lớp kế thừa hỗ trợ tương thích tên gọi số nhiều MemberTypesService.
    /// </summary>
    public class MemberTypesService : MemberTypeService
    {
        public MemberTypesService(IMemberTypeDAL memberTypeRepository) : base(memberTypeRepository)
        {
        }
    }
}
