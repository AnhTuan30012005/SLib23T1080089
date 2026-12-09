namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Phiếu mượn sách (Bảng Loans).
    /// Đóng vai trò phần đầu (Header) của một giao dịch mượn sách: ai mượn, nhân viên lập phiếu, thời điểm mượn và trạng thái phiếu.
    /// </summary>
    public class Loan
    {
        /// <summary>
        /// Mã định danh phiếu mượn (Khóa chính, tự tăng).
        /// </summary>
        public int LoanId { get; set; }

        /// <summary>
        /// Mã số phiếu mượn nghiệp vụ (duy nhất, ví dụ: 'LN-202610-0001').
        /// </summary>
        public string LoanCode { get; set; } = string.Empty;

        /// <summary>
        /// Mã bạn đọc mượn sách (Khóa ngoại tham chiếu Members).
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// Mã nhân viên lập phiếu mượn (Khóa ngoại tham chiếu Employees, có thể null).
        /// </summary>
        public int? EmployeeId { get; set; }

        /// <summary>
        /// Thời điểm thực hiện lập phiếu mượn.
        /// </summary>
        public DateTime BorrowedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Trạng thái phiếu mượn ('Active': Đang mượn, 'Completed': Đã trả hết, 'Cancelled': Đã hủy).
        /// </summary>
        public string LoanStatus { get; set; } = "Active";

        /// <summary>
        /// Ghi chú về giao dịch mượn sách.
        /// </summary>
        public string? Notes { get; set; }
    }
}
