namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Nhà xuất bản (Bảng Publishers).
    /// Lưu trữ thông tin các nhà xuất bản của các đầu sách.
    /// </summary>
    public class Publisher
    {
        /// <summary>
        /// Mã định danh nhà xuất bản (Khóa chính, tự tăng).
        /// </summary>
        public int PublisherId { get; set; }

        /// <summary>
        /// Tên nhà xuất bản.
        /// </summary>
        public string PublisherName { get; set; } = string.Empty;

        /// <summary>
        /// Địa chỉ của nhà xuất bản.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Số điện thoại liên lạc.
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Địa chỉ email liên hệ.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Địa chỉ website chính thức.
        /// </summary>
        public string? Website { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (true: đang dùng, false: ngừng dùng - cờ xóa mềm).
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Thời điểm tạo bản ghi.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
