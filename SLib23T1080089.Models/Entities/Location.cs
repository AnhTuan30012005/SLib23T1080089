namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Vị trí lưu trữ vật lý của sách (Bảng Locations).
    /// Quản lý phân định vị trí cụ thể trong thư viện theo tầng, phòng, kệ sách.
    /// </summary>
    public class Location
    {
        /// <summary>
        /// Mã định danh vị trí (Khóa chính, tự tăng).
        /// </summary>
        public int LocationId { get; set; }

        /// <summary>
        /// Mã ký hiệu vị trí nghiệp vụ (duy nhất, ví dụ: 'LOC-T1-P101-K01').
        /// </summary>
        public string LocationCode { get; set; } = string.Empty;

        /// <summary>
        /// Tên mô tả ngắn gọn về vị trí.
        /// </summary>
        public string LocationName { get; set; } = string.Empty;

        /// <summary>
        /// Tầng lưu trữ (ví dụ: Tầng 1, Tầng 2).
        /// </summary>
        public string? Floor { get; set; }

        /// <summary>
        /// Phòng lưu trữ (ví dụ: Phòng đọc mở, Phòng tra cứu).
        /// </summary>
        public string? Room { get; set; }

        /// <summary>
        /// Kệ / Dãy giá sách (ví dụ: Kệ 01, Kệ 02).
        /// </summary>
        public string? Shelf { get; set; }

        /// <summary>
        /// Ghi chú, mô tả chi tiết thêm về vị trí lưu trữ.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (true: đang dùng, false: ngừng dùng - cờ xóa mềm).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
