namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể liên kết Đầu sách - Thể loại (Bảng BookCategories).
    /// Biểu diễn mối quan hệ nhiều - nhiều giữa Books và Categories.
    /// </summary>
    public class BookCategory
    {
        /// <summary>
        /// Mã đầu sách (Khóa chính kết hợp, khóa ngoại tham chiếu Books).
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Mã thể loại (Khóa chính kết hợp, khóa ngoại tham chiếu Categories).
        /// </summary>
        public int CategoryId { get; set; }
    }
}
