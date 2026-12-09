namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Loại bạn đọc (Bảng MemberTypes).
    /// Quy định các chính sách mượn sách tương ứng (hạn mức số sách, số ngày mượn, số lần gia hạn).
    /// </summary>
    public class MemberType
    {
        /// <summary>
        /// Mã định danh loại bạn đọc (Khóa chính, tự tăng).
        /// </summary>
        public int MemberTypeId { get; set; }

        /// <summary>
        /// Tên loại bạn đọc (duy nhất, ví dụ: 'Sinh viên', 'Giảng viên', 'Nghiên cứu sinh').
        /// </summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// Số lượng bản sao sách tối đa được mượn cùng lúc (không âm). Mặc định là 3.
        /// </summary>
        public int MaxActiveLoans { get; set; } = 3;

        /// <summary>
        /// Thời hạn mượn sách mặc định (tính theo số ngày, > 0). Mặc định là 14 ngày.
        /// </summary>
        public int LoanPeriodDays { get; set; } = 14;

        /// <summary>
        /// Số lần tối đa được phép gia hạn thêm cho mỗi lượt mượn (>= 0). Mặc định là 0.
        /// </summary>
        public int MaxRenewals { get; set; } = 0;

        /// <summary>
        /// Trạng thái hoạt động (true: đang áp dụng, false: ngừng áp dụng - cờ xóa mềm).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
