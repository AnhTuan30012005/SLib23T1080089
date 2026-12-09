namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Bản sao sách / Cuốn sách vật lý (Bảng BookCopies).
    /// Lưu trữ thông tin từng cuốn sách cụ thể thuộc một đầu sách, được định danh bằng mã vạch và phục vụ cho mượn.
    /// </summary>
    public class BookCopy
    {
        /// <summary>
        /// Mã định danh bản sao sách (Khóa chính, tự tăng).
        /// </summary>
        public int BookCopyId { get; set; }

        /// <summary>
        /// Mã đầu sách tương ứng (Khóa ngoại tham chiếu Books).
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Mã vạch định danh duy nhất dán trên gáy/bìa cuốn sách vật lý.
        /// </summary>
        public string Barcode { get; set; } = string.Empty;

        /// <summary>
        /// Mã vị trí lưu trữ thực tế trên kệ sách (Khóa ngoại tham chiếu Locations).
        /// </summary>
        public int? LocationId { get; set; }

        /// <summary>
        /// Ngày nhập bản sao vào kho thư viện.
        /// </summary>
        public DateTime? AcquisitionDate { get; set; }

        /// <summary>
        /// Đơn giá khi mua hoặc nhập kho (không âm).
        /// </summary>
        public decimal? AcquisitionPrice { get; set; }

        /// <summary>
        /// Tình trạng vật lý của cuốn sách ('New', 'Good', 'Fair', 'Damaged').
        /// </summary>
        public string CopyCondition { get; set; } = "Good";

        /// <summary>
        /// Trạng thái lưu thông của bản sao ('Available', 'OnLoan', 'Reserved', 'Lost', 'Withdrawn').
        /// </summary>
        public string CopyStatus { get; set; } = "Available";

        /// <summary>
        /// Ghi chú riêng về cuốn sách (ví dụ: rách bìa góc, có chữ ký tác giả...).
        /// </summary>
        public string? Notes { get; set; }
    }
}
