namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Chi tiết phiếu mượn (Bảng LoanItems).
    /// Quản lý từng bản sao sách cụ thể trong giao dịch mượn, hạn trả, thời điểm trả và tình trạng sách khi trả.
    /// </summary>
    public class LoanItem
    {
        /// <summary>
        /// Mã định danh dòng chi tiết mượn (Khóa chính, tự tăng).
        /// </summary>
        public int LoanItemId { get; set; }

        /// <summary>
        /// Mã phiếu mượn tương ứng (Khóa ngoại tham chiếu Loans).
        /// </summary>
        public int LoanId { get; set; }

        /// <summary>
        /// Mã bản sao sách được mượn (Khóa ngoại tham chiếu BookCopies).
        /// </summary>
        public int BookCopyId { get; set; }

        /// <summary>
        /// Thời hạn phải trả cuốn sách này.
        /// </summary>
        public DateTime DueAt { get; set; }

        /// <summary>
        /// Thời điểm bạn đọc thực tế trả sách hoặc thời điểm ghi nhận mất sách (null nếu đang mượn).
        /// </summary>
        public DateTime? ReturnedAt { get; set; }

        /// <summary>
        /// Trạng thái chi tiết của bản sao trong đợt mượn ('Borrowed': Đang mượn, 'Returned': Đã trả, 'Lost': Báo mất).
        /// </summary>
        public string ItemStatus { get; set; } = "Borrowed";

        /// <summary>
        /// Tình trạng vật lý của cuốn sách khi được trả ('New', 'Good', 'Fair', 'Damaged', null nếu chưa trả).
        /// </summary>
        public string? ReturnCondition { get; set; }

        /// <summary>
        /// Ghi chú riêng cho đầu sách được trả (ví dụ: làm ướt trang, trả trễ 2 ngày...).
        /// </summary>
        public string? Notes { get; set; }
    }
}
