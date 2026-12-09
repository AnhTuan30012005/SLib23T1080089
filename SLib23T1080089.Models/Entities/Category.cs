namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Thể loại / Chủ đề sách (Bảng Categories).
    /// Hỗ trợ cấu trúc phân cấp cây danh mục (cha - con) qua thuộc tính ParentCategoryId.
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Mã định danh thể loại (Khóa chính, tự tăng).
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Tên của thể loại / chủ đề.
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// Mã thể loại cha (Khóa ngoại tự tham chiếu; null nếu là thể loại gốc cao nhất).
        /// </summary>
        public int? ParentCategoryId { get; set; }

        /// <summary>
        /// Mô tả chi tiết về thể loại / chủ đề.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Trạng thái hoạt động (true: đang dùng, false: ngừng dùng - cờ xóa mềm).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
