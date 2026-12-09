using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;
using System.Text.RegularExpressions;

namespace SLib23T1080089.BusinessLayer
{
    /// <summary>
    /// Lớp cung cấp các dịch vụ nghiệp vụ, kiểm tra tính hợp lệ dữ liệu và điều phối các thao tác liên quan đến Nhà xuất bản (Publisher).
    /// Tuân thủ nguyên tắc ném ngoại lệ (throw Exception) khi phát sinh lỗi dữ liệu hoặc vi phạm quy tắc nghiệp vụ.
    /// </summary>
    public class PublisherService : IPublisherService
    {
        private readonly IPublisherDAL _publisherRepository;

        /// <summary>
        /// Khởi tạo PublisherService với repository nhà xuất bản được cung cấp qua Dependency Injection.
        /// </summary>
        /// <param name="publisherRepository">Đối tượng IPublisherDAL hoặc IPublisherRepository xử lý dữ liệu nhà xuất bản</param>
        /// <exception cref="ArgumentNullException">Bắn ra khi publisherRepository truyền vào là null</exception>
        public PublisherService(IPublisherDAL publisherRepository)
        {
            _publisherRepository = publisherRepository ?? throw new ArgumentNullException(nameof(publisherRepository), "Repository nhà xuất bản không được phép null.");
        }

        #region Các phương thức nghiệp vụ chính

        /// <summary>
        /// Lấy danh sách tất cả các nhà xuất bản có trong cơ sở dữ liệu.
        /// </summary>
        public async Task<List<Publisher>> GetAllPublishersAsync()
        {
            var list = await _publisherRepository.ListAsync();
            return list ?? new List<Publisher>();
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một nhà xuất bản theo mã định danh (Id).
        /// </summary>
        public async Task<Publisher> GetPublisherByIdAsync(int publisherId)
        {
            if (publisherId <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản không hợp lệ. Mã nhà xuất bản phải lớn hơn 0.", nameof(publisherId));
            }

            var publisher = await _publisherRepository.GetAsync(publisherId);
            if (publisher == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhà xuất bản có mã Id = {publisherId} trong hệ thống.");
            }

            return publisher;
        }

        /// <summary>
        /// Thêm mới một nhà xuất bản vào cơ sở dữ liệu sau khi kiểm tra tính hợp lệ của dữ liệu đầu vào.
        /// </summary>
        public async Task<int> AddPublisherAsync(Publisher publisher)
        {
            if (publisher == null)
            {
                throw new ArgumentNullException(nameof(publisher), "Dữ liệu nhà xuất bản thêm mới không được phép null.");
            }

            ValidateAndNormalizePublisher(publisher);

            var newId = await _publisherRepository.AddAsync(publisher);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới nhà xuất bản thất bại trong cơ sở dữ liệu. Không nhận được mã định danh sinh ra.");
            }

            publisher.PublisherId = newId;
            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin nhà xuất bản đã tồn tại sau khi kiểm tra sự tồn tại và tính hợp lệ của dữ liệu.
        /// </summary>
        public async Task<bool> UpdatePublisherAsync(Publisher publisher)
        {
            if (publisher == null)
            {
                throw new ArgumentNullException(nameof(publisher), "Dữ liệu nhà xuất bản cập nhật không được phép null.");
            }

            if (publisher.PublisherId <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản cần cập nhật không hợp lệ. Mã nhà xuất bản phải lớn hơn 0.", nameof(publisher.PublisherId));
            }

            var existing = await _publisherRepository.GetAsync(publisher.PublisherId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhà xuất bản có mã Id = {publisher.PublisherId} để cập nhật.");
            }

            ValidateAndNormalizePublisher(publisher);

            var success = await _publisherRepository.UpdateAsync(publisher);
            if (!success)
            {
                throw new InvalidOperationException($"Cập nhật thông tin nhà xuất bản có mã Id = {publisher.PublisherId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Xóa một nhà xuất bản khỏi cơ sở dữ liệu sau khi kiểm tra sự tồn tại và ràng buộc toàn vẹn dữ liệu.
        /// </summary>
        public async Task<bool> DeletePublisherAsync(int publisherId)
        {
            if (publisherId <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản cần xóa không hợp lệ. Mã nhà xuất bản phải lớn hơn 0.", nameof(publisherId));
            }

            var existing = await _publisherRepository.GetAsync(publisherId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhà xuất bản có mã Id = {publisherId} để xóa.");
            }

            // Kiểm tra ràng buộc tham chiếu: đang có sách thuộc nhà xuất bản này
            var inUse = await _publisherRepository.InUseAsync(publisherId);
            if (inUse)
            {
                throw new InvalidOperationException(
                    $"Không thể xóa nhà xuất bản '{existing.PublisherName}' (Mã: {publisherId}) vì hiện đang có sách trong thư viện liên kết với nhà xuất bản này! " +
                    "Vui lòng chuyển đổi thông tin nhà xuất bản của các đầu sách trước, hoặc chuyển trạng thái sang ngừng dùng (IsActive = false).");
            }

            var success = await _publisherRepository.DeleteAsync(publisherId);
            if (!success)
            {
                throw new InvalidOperationException($"Xóa nhà xuất bản có mã Id = {publisherId} thất bại trong cơ sở dữ liệu.");
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra xem nhà xuất bản có đang được liên kết với bất kỳ đầu sách nào trong hệ thống hay không.
        /// </summary>
        public async Task<bool> InUseAsync(int publisherId)
        {
            if (publisherId <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản không hợp lệ. Mã nhà xuất bản phải lớn hơn 0.", nameof(publisherId));
            }

            return await _publisherRepository.InUseAsync(publisherId);
        }

        /// <summary>
        /// Thay đổi trạng thái hoạt động (kích hoạt hoặc ngừng hoạt động - xóa mềm) của nhà xuất bản.
        /// </summary>
        public async Task<bool> ChangeStatusAsync(int publisherId, bool isActive)
        {
            if (publisherId <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản không hợp lệ. Mã nhà xuất bản phải lớn hơn 0.", nameof(publisherId));
            }

            var publisher = await _publisherRepository.GetAsync(publisherId);
            if (publisher == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhà xuất bản có mã Id = {publisherId} để thay đổi trạng thái.");
            }

            publisher.IsActive = isActive;
            var success = await _publisherRepository.UpdateAsync(publisher);
            if (!success)
            {
                throw new InvalidOperationException($"Thay đổi trạng thái nhà xuất bản có mã Id = {publisherId} thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Tìm kiếm danh sách nhà xuất bản theo từ khóa trong tên, địa chỉ, email, số điện thoại.
        /// </summary>
        public async Task<List<Publisher>> SearchPublishersAsync(string? keyword)
        {
            var all = await _publisherRepository.ListAsync();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return all;
            }

            var trimmedKeyword = keyword.Trim();
            return all
                .Where(p => (!string.IsNullOrEmpty(p.PublisherName) && p.PublisherName.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(p.Address) && p.Address.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(p.Email) && p.Email.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(p.Phone) && p.Phone.Contains(trimmedKeyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        #endregion

        #region Các phương thức tương thích tiện ích (Aliases)

        public Task<List<Publisher>> ListAsync() => GetAllPublishersAsync();
        public Task<Publisher> GetAsync(int id) => GetPublisherByIdAsync(id);
        public Task<int> AddAsync(Publisher data) => AddPublisherAsync(data);
        public Task<bool> UpdateAsync(Publisher data) => UpdatePublisherAsync(data);
        public Task<bool> DeleteAsync(int id) => DeletePublisherAsync(id);

        #endregion

        #region Phương thức kiểm tra dữ liệu nội bộ (Validation)

        private static void ValidateAndNormalizePublisher(Publisher publisher)
        {
            // 1. Kiểm tra tên nhà xuất bản (PublisherName)
            if (string.IsNullOrWhiteSpace(publisher.PublisherName))
            {
                throw new ArgumentException("Tên nhà xuất bản không được để trống hoặc chỉ chứa khoảng trắng.", nameof(publisher.PublisherName));
            }

            publisher.PublisherName = publisher.PublisherName.Trim();
            if (publisher.PublisherName.Length > 200)
            {
                throw new ArgumentException("Tên nhà xuất bản không được vượt quá 200 ký tự.", nameof(publisher.PublisherName));
            }

            // 2. Chuẩn hóa địa chỉ (Address)
            if (!string.IsNullOrWhiteSpace(publisher.Address))
            {
                publisher.Address = publisher.Address.Trim();
                if (publisher.Address.Length > 300)
                {
                    throw new ArgumentException("Địa chỉ không được vượt quá 300 ký tự.", nameof(publisher.Address));
                }
            }
            else
            {
                publisher.Address = null;
            }

            // 3. Chuẩn hóa số điện thoại (Phone)
            if (!string.IsNullOrWhiteSpace(publisher.Phone))
            {
                publisher.Phone = publisher.Phone.Trim();
                if (publisher.Phone.Length > 20)
                {
                    throw new ArgumentException("Số điện thoại không được vượt quá 20 ký tự.", nameof(publisher.Phone));
                }
            }
            else
            {
                publisher.Phone = null;
            }

            // 4. Kiểm tra email (Email)
            if (!string.IsNullOrWhiteSpace(publisher.Email))
            {
                publisher.Email = publisher.Email.Trim();
                if (publisher.Email.Length > 254)
                {
                    throw new ArgumentException("Địa chỉ email không được vượt quá 254 ký tự.", nameof(publisher.Email));
                }

                if (!Regex.IsMatch(publisher.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    throw new ArgumentException($"Địa chỉ email '{publisher.Email}' không đúng định dạng chuẩn.", nameof(publisher.Email));
                }
            }
            else
            {
                publisher.Email = null;
            }

            // 5. Chuẩn hóa Website
            if (!string.IsNullOrWhiteSpace(publisher.Website))
            {
                publisher.Website = publisher.Website.Trim();
                if (publisher.Website.Length > 300)
                {
                    throw new ArgumentException("Địa chỉ website không được vượt quá 300 ký tự.", nameof(publisher.Website));
                }
            }
            else
            {
                publisher.Website = null;
            }
        }

        #endregion
    }

    /// <summary>
    /// Lớp kế thừa hỗ trợ tương thích tên gọi số nhiều PublishersService.
    /// </summary>
    public class PublishersService : PublisherService
    {
        public PublishersService(IPublisherDAL publisherRepository) : base(publisherRepository)
        {
        }
    }
}
