namespace SLib23T1080089.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho Nhân viên thư viện (Bảng Employees).
    /// Lưu trữ thông tin nhân viên phục vụ quản lý và lập phiếu mượn/trả.
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Mã định danh nhân viên (Khóa chính, tự tăng).
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Tên của nhân viên.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Họ và tên đệm của nhân viên.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Ngày tháng năm sinh của nhân viên.
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Địa chỉ thư điện tử (email) của nhân viên.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Số điện thoại liên hệ của nhân viên.
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Địa chỉ nơi ở của nhân viên.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Mật khẩu đăng nhập hệ thống.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Trạng thái làm việc (true: đang làm việc, false: đã nghỉ việc).
        /// </summary>
        public bool IsWorking { get; set; } = true;

        /// <summary>
        /// Thuộc tính tiện ích: Họ và tên đầy đủ của nhân viên.
        /// </summary>
        public string FullName => $"{LastName} {FirstName}".Trim();
    }
}
