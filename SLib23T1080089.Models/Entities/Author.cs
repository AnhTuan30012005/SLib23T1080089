namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Tác giả (Bảng Authors).
    /// Lưu trữ thông tin tiểu sử và năm sinh, năm mất của các tác giả.
    /// </summary>
    public class Author
    {
        /// <summary>
        /// Mã định danh tác giả (Khóa chính, tự tăng).
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Họ và tên của tác giả.
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// Tiểu sử, quá trình sáng tác và thông tin vắn tắt về tác giả.
        /// </summary>
        public string? Biography { get; set; }

        /// <summary>
        /// Ngày tháng năm sinh của tác giả.
        /// </summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>
        /// Ngày tháng năm mất của tác giả (nếu có, không nhỏ hơn ngày sinh).
        /// </summary>
        public DateTime? DeathDate { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (true: đang dùng, false: ngừng dùng - cờ xóa mềm).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
