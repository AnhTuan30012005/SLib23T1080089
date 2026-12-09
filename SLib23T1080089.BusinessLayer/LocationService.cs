using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Lớp cung cấp các dịch vụ nghiệp vụ, kiểm tra tính hợp lệ dữ liệu và điều phối các thao tác liên quan đến Vị trí lưu trữ sách (Location).
    /// Tuân thủ nguyên tắc ném ngoại lệ (throw Exception) khi phát sinh lỗi dữ liệu hoặc vi phạm quy tắc nghiệp vụ.
    /// </summary>
    public class LocationService : ILocationService
    {
        private readonly ILocationDAL _locationRepository;

        /// <summary>
        /// Khởi tạo LocationService với repository vị trí được cung cấp qua Dependency Injection.
        /// </summary>
        /// <param name="locationRepository">Đối tượng ILocationDAL hoặc ILocationRepository xử lý dữ liệu vị trí</param>
        /// <exception cref="ArgumentNullException">Bắn ra khi locationRepository truyền vào là null</exception>
        public LocationService(ILocationDAL locationRepository)
        {
            _locationRepository = locationRepository ?? throw new ArgumentNullException(nameof(locationRepository), "Repository vị trí không được phép null.");
        }

        #region Các phương thức nghiệp vụ chính

        /// <summary>
        /// Lấy danh sách tất cả các vị trí có trong cơ sở dữ liệu.
        /// </summary>
        public async Task<List<Location>> GetAllLocationsAsync()
        {
            var list = await _locationRepository.ListAsync();
            return list ?? new List<Location>();
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một vị trí theo mã định danh (Id).
        /// </summary>
        public async Task<Location> GetLocationByIdAsync(int locationId)
        {
            if (locationId <= 0)
            {
                throw new ArgumentException("Mã vị trí không hợp lệ. Mã vị trí phải lớn hơn 0.", nameof(locationId));
            }

            var location = await _locationRepository.GetAsync(locationId);
            if (location == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy vị trí có mã Id = {locationId} trong hệ thống.");
            }

            return location;
        }

        /// <summary>
        /// Lấy thông tin vị trí lưu trữ theo mã ký hiệu nghiệp vụ (LocationCode).
        /// </summary>
        public async Task<Location?> GetLocationByCodeAsync(string locationCode)
        {
            if (string.IsNullOrWhiteSpace(locationCode))
            {
                return null;
            }

            var trimmed = locationCode.Trim();
            var all = await _locationRepository.ListAsync();
            return all.FirstOrDefault(l => l.LocationCode.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Thêm mới một vị trí vào cơ sở dữ liệu sau khi kiểm tra tính hợp lệ của dữ liệu đầu vào.
        /// </summary>
        public async Task<int> AddLocationAsync(Location location)
        {
            if (location == null)
            {
                throw new ArgumentNullException(nameof(location), "Dữ liệu vị trí thêm mới không được phép null.");
            }

            await ValidateAndNormalizeLocationAsync(location, isNew: true);

            var newId = await _locationRepository.AddAsync(location);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới vị trí thất bại trong cơ sở dữ liệu. Không nhận được mã định danh sinh ra.");
            }

            location.LocationId = newId;
            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin vị trí đã tồn tại sau khi kiểm tra sự tồn tại và tính hợp lệ của dữ liệu.
        /// </summary>
        public async Task<bool> UpdateLocationAsync(Location location)
        {
            if (location == null)
            {
                throw new ArgumentNullException(nameof(location), "Dữ liệu vị trí cập nhật không được phép null.");
            }

            if (location.LocationId <= 0)
            {
                throw new ArgumentException("Mã vị trí cần cập nhật không hợp lệ. Mã vị trí phải lớn hơn 0.", nameof(location.LocationId));
            }

            var existing = await _locationRepository.GetAsync(location.LocationId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy vị trí có mã Id = {location.LocationId} để cập nhật.");
            }

            await ValidateAndNormalizeLocationAsync(location, isNew: false);

            var success = await _locationRepository.UpdateAsync(location);
            if (!success)
            {
                throw new InvalidOperationException($"Cập nhật thông tin vị trí có mã Id = {location.LocationId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Xóa một vị trí khỏi cơ sở dữ liệu sau khi kiểm tra sự tồn tại và ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        public async Task<bool> DeleteLocationAsync(int locationId)
        {
            if (locationId <= 0)
            {
                throw new ArgumentException("Mã vị trí cần xóa không hợp lệ. Mã vị trí phải lớn hơn 0.", nameof(locationId));
            }

            var existing = await _locationRepository.GetAsync(locationId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy vị trí có mã Id = {locationId} để xóa.");
            }

            // Kiểm tra ràng buộc tham chiếu: đang có bản sao sách được xếp ở vị trí này
            var inUse = await _locationRepository.InUseAsync(locationId);
            if (inUse)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa vị trí '{existing.LocationName}' (Mã ký hiệu: {existing.LocationCode}) vì hiện đang có sách trong thư viện xếp tại vị trí này! " +
                    "Vui lòng chuyển vị trí lưu trữ của các bản sao sách trước, hoặc chuyển trạng thái sang ngừng dùng (IsActive = false).");
            }

            var success = await _locationRepository.DeleteAsync(locationId);
            if (!success)
            {
                throw new InvalidOperationException($"Xóa vị trí có mã Id = {locationId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra xem vị trí có đang được sử dụng để chứa bản sao sách nào hay không.
        /// </summary>
        public async Task<bool> InUseAsync(int locationId)
        {
            if (locationId <= 0)
            {
                throw new ArgumentException("Mã vị trí không hợp lệ. Mã vị trí phải lớn hơn 0.", nameof(locationId));
            }

            return await _locationRepository.InUseAsync(locationId);
        }

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt hoặc ngừng hoạt động - xóa mềm) của vị trí.
        /// </summary>
        public async Task<bool> ChangeStatusAsync(int locationId, bool isActive)
        {
            if (locationId <= 0)
            {
                throw new ArgumentException("Mã vị trí không hợp lệ. Mã vị trí phải lớn hơn 0.", nameof(locationId));
            }

            var location = await _locationRepository.GetAsync(locationId);
            if (location == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy vị trí có mã Id = {locationId} để thay đổi trạng thái.");
            }

            location.IsActive = isActive;
            var success = await _locationRepository.UpdateAsync(location);
            if (!success)
            {
                throw new InvalidOperationException($"Thay đổi trạng thái vị trí có mã Id = {locationId} thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Tìm kiếm danh sách vị trí theo từ khóa trong mã, tên, tầng, phòng, kệ sách.
        /// </summary>
        public async Task<List<Location>> SearchLocationsAsync(string? keyword)
        {
            var all = await _locationRepository.ListAsync();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return all;
            }

            var trimmedKeyword = keyword.Trim();
            return all
                .Where(l => (!string.IsNullOrEmpty(l.LocationName) && l.LocationName.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(l.LocationCode) && l.LocationCode.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(l.Floor) && l.Floor.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(l.Room) && l.Room.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(l.Shelf) && l.Shelf.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        #endregion

        #region Các phương thức tương thích tiện ích (Aliases)

        public Task<List<Location>> ListAsync() => GetAllLocationsAsync();
        public Task<Location> GetAsync(int id) => GetLocationByIdAsync(id);
        public Task<int> AddAsync(Location data) => AddLocationAsync(data);
        public Task<bool> UpdateAsync(Location data) => UpdateLocationAsync(data);
        public Task<bool> DeleteAsync(int id) => DeleteLocationAsync(id);

        #endregion

        #region Phương thức kiểm tra dữ liệu nội bộ (Validation)

        private async Task ValidateAndNormalizeLocationAsync(Location location, bool isNew)
        {
            // 1. Kiểm tra mã ký hiệu vị trí (LocationCode)
            if (string.IsNullOrWhiteSpace(location.LocationCode))
            {
                throw new ArgumentException("Mã ký hiệu vị trí không được để trống hoặc chỉ chứa khoảng trắng.", nameof(location.LocationCode));
            }

            location.LocationCode = location.LocationCode.Trim();
            if (location.LocationCode.Length > 30)
            {
                throw new ArgumentException("Mã ký hiệu vị trí không được vượt quá 30 ký tự.", nameof(location.LocationCode));
            }

            // 2. Kiểm tra tên vị trí (LocationName)
            if (string.IsNullOrWhiteSpace(location.LocationName))
            {
                throw new ArgumentException("Tên vị trí không được để trống hoặc chỉ chứa khoảng trắng.", nameof(location.LocationName));
            }

            location.LocationName = location.LocationName.Trim();
            if (location.LocationName.Length > 150)
            {
                throw new ArgumentException("Tên vị trí không được vượt quá 150 ký tự.", nameof(location.LocationName));
            }

            // 3. Chuẩn hóa Tầng (Floor)
            location.Floor = !string.IsNullOrWhiteSpace(location.Floor) ? location.Floor.Trim() : null;
            if (location.Floor != null && location.Floor.Length > 30)
            {
                throw new ArgumentException("Thông tin Tầng không được vượt quá 30 ký tự.", nameof(location.Floor));
            }

            // 4. Chuẩn hóa Phòng (Room)
            location.Room = !string.IsNullOrWhiteSpace(location.Room) ? location.Room.Trim() : null;
            if (location.Room != null && location.Room.Length > 50)
            {
                throw new ArgumentException("Thông tin Phòng không được vượt quá 50 ký tự.", nameof(location.Room));
            }

            // 5. Chuẩn hóa Kệ / Dãy (Shelf)
            location.Shelf = !string.IsNullOrWhiteSpace(location.Shelf) ? location.Shelf.Trim() : null;
            if (location.Shelf != null && location.Shelf.Length > 50)
            {
                throw new ArgumentException("Thông tin Kệ/Dãy giá sách không được vượt quá 50 ký tự.", nameof(location.Shelf));
            }

            // 6. Chuẩn hóa Mô tả (Description)
            location.Description = !string.IsNullOrWhiteSpace(location.Description) ? location.Description.Trim() : null;
            if (location.Description != null && location.Description.Length > 300)
            {
                throw new ArgumentException("Mô tả vị trí không được vượt quá 300 ký tự.", nameof(location.Description));
            }

            // 7. Kiểm tra tính duy nhất của LocationCode (UQ_Locations_Code)
            var all = await _locationRepository.ListAsync();
            var duplicate = all.FirstOrDefault(l =>
                l.LocationCode.Equals(location.LocationCode, StringComparison.OrdinalIgnoreCase) &&
                (isNew || l.LocationId != location.LocationId));

            if (duplicate != null)
            {
                throw new ArgumentException($"Mã ký hiệu vị trí '{location.LocationCode}' đã tồn tại trong hệ thống (trùng với: '{duplicate.LocationName}').", nameof(location.LocationCode));
            }
        }

        #endregion
    }

    /// <summary>
    /// Lớp kế thừa hỗ trợ tương thích tên gọi số nhiều LocationsService.
    /// </summary>
    public class LocationsService : LocationService
    {
        public LocationsService(ILocationDAL locationRepository) : base(locationRepository)
        {
        }
    }
}
