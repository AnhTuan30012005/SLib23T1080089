namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Ngôn ngữ của sách (Bảng Languages).
    /// </summary>
    public class Language
    {
        /// <summary>
        /// Mã định danh ngôn ngữ (Khóa chính, tự tăng).
        /// </summary>
        public int LanguageId { get; set; }

        /// <summary>
        /// Mã chuẩn ngôn ngữ (duy nhất, ví dụ: 'vi', 'en', 'fr').
        /// </summary>
        public string LanguageCode { get; set; } = string.Empty;

        /// <summary>
        /// Tên đầy đủ của ngôn ngữ (ví dụ: Tiếng Việt, Tiếng Anh).
        /// </summary>
        public string LanguageName { get; set; } = string.Empty;

        /// <summary>
        /// Trạng thái hoạt động (true: đang dùng, false: ngừng dùng - cờ xóa mềm).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
