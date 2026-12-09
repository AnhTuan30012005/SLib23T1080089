namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Đầu sách (Bảng Books).
    /// Lưu trữ thông tin thư mục, bản ghi mô tả tổng quan của ấn phẩm.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Mã định danh đầu sách (Khóa chính, tự tăng).
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Mã tiêu chuẩn quốc tế cho sách (ISBN), duy nhất khi có giá trị.
        /// </summary>
        public string? ISBN { get; set; }

        /// <summary>
        /// Nhan đề chính của cuốn sách.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Nhan đề phụ hoặc tiêu đề bổ trợ của cuốn sách.
        /// </summary>
        public string? Subtitle { get; set; }

        /// <summary>
        /// Mã nhà xuất bản (Khóa ngoại tham chiếu đến bảng Publishers).
        /// </summary>
        public int? PublisherId { get; set; }

        /// <summary>
        /// Mã ngôn ngữ của sách (Khóa ngoại tham chiếu đến bảng Languages).
        /// </summary>
        public int? LanguageId { get; set; }

        /// <summary>
        /// Năm xuất bản (trong khoảng từ 1000 đến 9999).
        /// </summary>
        public short? PublicationYear { get; set; }

        /// <summary>
        /// Lần xuất bản / phiên bản tái bản (ví dụ: Tái bản lần 2, Ấn bản đặc biệt...).
        /// </summary>
        public string? Edition { get; set; }

        /// <summary>
        /// Tóm tắt nội dung, giới thiệu về cuốn sách.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Tổng số trang của sách (> 0).
        /// </summary>
        public int? PageCount { get; set; }

        /// <summary>
        /// Đường dẫn lưu trữ hình ảnh bìa sách.
        /// </summary>
        public string? CoverImagePath { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (true: đang dùng, false: ngừng dùng - cờ xóa mềm).
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Thời điểm tạo bản ghi đầu sách.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Thời điểm cập nhật thông tin đầu sách gần nhất.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
