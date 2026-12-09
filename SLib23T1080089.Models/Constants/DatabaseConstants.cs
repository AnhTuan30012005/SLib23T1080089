namespace SLib23T1080089.Models.Constants
{
    /// <summary>
    /// Lớp định nghĩa các giá trị hằng số tương ứng với các giá trị cố định (Enum-like) 
    /// được quy định trong các ràng buộc CHECK của Cơ sở dữ liệu LibraryManagementDB.
    /// Quy tắc đặt tên: TENBANG_TENCOT_GIATRI
    /// </summary>
    public static class DatabaseConstants
    {
        #region Bảng BookCopies (Bản sao sách)

        // 1. Cột CopyCondition: Tình trạng vật lý của cuốn sách ('New', 'Good', 'Fair', 'Damaged')
        /// <summary>
        /// Tình trạng vật lý bản sao sách: Mới tinh, nguyên vẹn (New).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_NEW = "New";

        /// <summary>
        /// Tình trạng vật lý bản sao sách: Tốt, sử dụng bình thường (Good).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_GOOD = "Good";

        /// <summary>
        /// Tình trạng vật lý bản sao sách: Khá, có dấu hiệu đã qua sử dụng (Fair).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_FAIR = "Fair";

        /// <summary>
        /// Tình trạng vật lý bản sao sách: Bị hư hại, rách, bong bìa hoặc ẩm mốc (Damaged).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_DAMAGED = "Damaged";

        // 2. Cột CopyStatus: Trạng thái lưu thông của cuốn sách ('Available', 'OnLoan', 'Reserved', 'Lost', 'Withdrawn')
        /// <summary>
        /// Trạng thái lưu thông bản sao sách: Sẵn sàng trên giá để cho mượn (Available).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_AVAILABLE = "Available";

        /// <summary>
        /// Trạng thái lưu thông bản sao sách: Hiện đang được bạn đọc mượn (OnLoan).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_ONLOAN = "OnLoan";

        /// <summary>
        /// Trạng thái lưu thông bản sao sách: Đang được giữ chỗ / đặt trước (Reserved).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_RESERVED = "Reserved";

        /// <summary>
        /// Trạng thái lưu thông bản sao sách: Bị thất lạc hoặc độc giả làm mất (Lost).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_LOST = "Lost";

        /// <summary>
        /// Trạng thái lưu thông bản sao sách: Đã thanh lý hoặc rút khỏi lưu hành (Withdrawn).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_WITHDRAWN = "Withdrawn";

        #endregion

        #region Bảng Members (Bạn đọc)

        // 1. Cột Gender: Giới tính của bạn đọc ('Male', 'Female', 'Other')
        /// <summary>
        /// Giới tính bạn đọc: Nam (Male).
        /// </summary>
        public const string MEMBERS_GENDER_MALE = "Male";

        /// <summary>
        /// Giới tính bạn đọc: Nữ (Female).
        /// </summary>
        public const string MEMBERS_GENDER_FEMALE = "Female";

        /// <summary>
        /// Giới tính bạn đọc: Giới tính khác (Other).
        /// </summary>
        public const string MEMBERS_GENDER_OTHER = "Other";

        // 2. Cột MemberStatus: Trạng thái tài khoản/thẻ bạn đọc ('Active', 'Suspended', 'Expired', 'Closed')
        /// <summary>
        /// Trạng thái thẻ bạn đọc: Đang hoạt động bình thường, được phép mượn sách (Active).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Trạng thái thẻ bạn đọc: Đang bị tạm khóa hoặc đình chỉ do vi phạm nội quy (Suspended).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_SUSPENDED = "Suspended";

        /// <summary>
        /// Trạng thái thẻ bạn đọc: Đã hết hạn sử dụng thẻ, cần gia hạn (Expired).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_EXPIRED = "Expired";

        /// <summary>
        /// Trạng thái thẻ bạn đọc: Đã đóng tài khoản / hủy thẻ vĩnh viễn (Closed).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_CLOSED = "Closed";

        #endregion

        #region Bảng Loans (Phiếu mượn)

        // Cột LoanStatus: Trạng thái tổng thể của phiếu mượn ('Active', 'Completed', 'Cancelled')
        /// <summary>
        /// Trạng thái phiếu mượn: Đang hiệu lực, còn sách đang mượn chưa trả (Active).
        /// </summary>
        public const string LOANS_LOANSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Trạng thái phiếu mượn: Đã hoàn tất, toàn bộ sách đã được trả hoặc xử lý (Completed).
        /// </summary>
        public const string LOANS_LOANSTATUS_COMPLETED = "Completed";

        /// <summary>
        /// Trạng thái phiếu mượn: Đã hủy phiếu mượn (Cancelled).
        /// </summary>
        public const string LOANS_LOANSTATUS_CANCELLED = "Cancelled";

        #endregion

        #region Bảng LoanItems (Chi tiết phiếu mượn)

        // 1. Cột ItemStatus: Trạng thái của từng bản sao sách trong lượt mượn ('Borrowed', 'Returned', 'Lost')
        /// <summary>
        /// Trạng thái chi tiết mượn: Cuốn sách đang được mượn (Borrowed).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_BORROWED = "Borrowed";

        /// <summary>
        /// Trạng thái chi tiết mượn: Cuốn sách đã được trả lại thư viện (Returned).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_RETURNED = "Returned";

        /// <summary>
        /// Trạng thái chi tiết mượn: Cuốn sách được ghi nhận là đã mất (Lost).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_LOST = "Lost";

        // 2. Cột ReturnCondition: Tình trạng của cuốn sách khi được trả ('New', 'Good', 'Fair', 'Damaged')
        /// <summary>
        /// Tình trạng sách khi trả: Còn mới nguyên vẹn (New).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_NEW = "New";

        /// <summary>
        /// Tình trạng sách khi trả: Tốt, không hư hỏng (Good).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_GOOD = "Good";

        /// <summary>
        /// Tình trạng sách khi trả: Bình thường / khá (Fair).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_FAIR = "Fair";

        /// <summary>
        /// Tình trạng sách khi trả: Bị hư hỏng, ướt hoặc rách (Damaged).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_DAMAGED = "Damaged";

        #endregion
    }
}
