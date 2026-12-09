namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể liên kết Đầu sách - Tác giả (Bảng BookAuthors).
    /// Biểu diễn mối quan hệ nhiều - nhiều giữa Books và Authors, kèm thứ tự và vai trò.
    /// </summary>
    public class BookAuthor
    {
        /// <summary>
        /// Mã đầu sách (Khóa chính kết hợp, khóa ngoại tham chiếu Books).
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Mã tác giả (Khóa chính kết hợp, khóa ngoại tham chiếu Authors).
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Thứ tự hiển thị/độ ưu tiên của tác giả trong đầu sách (mặc định là 1, > 0).
        /// </summary>
        public short AuthorOrder { get; set; } = 1;

        /// <summary>
        /// Vai trò đóng góp (ví dụ: Tác giả chính, Đồng tác giả, Dịch giả, Chủ biên...).
        /// </summary>
        public string? Contribution { get; set; }
    }
}
