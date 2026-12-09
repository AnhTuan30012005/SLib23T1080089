namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Bạn đọc / Thành viên thư viện (Bảng Members).
    /// Lưu trữ thông tin cá nhân, tài khoản thẻ thư viện và trạng thái hoạt động của thẻ.
    /// </summary>
    public class Member
    {
        /// <summary>
        /// Mã định danh bạn đọc (Khóa chính, tự tăng).
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// Mã thẻ bạn đọc nghiệp vụ (duy nhất, ví dụ: 'MB-2026-0001').
        /// </summary>
        public string MemberCode { get; set; } = string.Empty;

        /// <summary>
        /// Mã loại bạn đọc (Khóa ngoại tham chiếu MemberTypes).
        /// </summary>
        public int MemberTypeId { get; set; }

        /// <summary>
        /// Họ và tên đầy đủ của bạn đọc.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Ngày tháng năm sinh của bạn đọc.
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Giới tính ('Male', 'Female', 'Other').
        /// </summary>
        public string? Gender { get; set; }

        /// <summary>
        /// Địa chỉ thư điện tử (email).
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Số điện thoại liên lạc.
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Địa chỉ nơi ở hiện tại.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Đơn vị công tác, khoa, lớp hoặc tổ chức trực thuộc.
        /// </summary>
        public string? Organization { get; set; }

        /// <summary>
        /// Thời điểm đăng ký mở thẻ thư viện.
        /// </summary>
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Ngày hết hạn sử dụng thẻ thư viện (nếu có, không trước ngày đăng ký).
        /// </summary>
        public DateTime? ExpiredAt { get; set; }

        /// <summary>
        /// Trạng thái thẻ bạn đọc ('Active', 'Suspended', 'Expired', 'Closed').
        /// </summary>
        public string MemberStatus { get; set; } = "Active";

        /// <summary>
        /// Ghi chú thêm về thông tin bạn đọc.
        /// </summary>
        public string? Notes { get; set; }
    }
}
