using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    public class LoanService(
        ILoanRepository _loanRepository,
        IMemberRepository _memberRepository,
        IMemberTypeRepository _memberTypeRepository) : ILoanService
    {
        private static readonly HashSet<string> ValidReturnConditions = ["New", "Good", "Fair", "Damaged"];

        public async Task<List<Loan>> GetAllLoansAsync() => await _loanRepository.ListAsync() ?? [];

        public async Task<Loan> GetLoanByIdAsync(int loanId)
        {
            if (loanId <= 0) throw new ArgumentException("Mã phiếu mượn không hợp lệ.");
            return await _loanRepository.GetAsync(loanId)
                ?? throw new KeyNotFoundException($"Không tìm thấy phiếu mượn mã #{loanId}.");
        }

        public Task<List<LoanItem>> GetLoanItemsAsync(int loanId) => _loanRepository.ListItemsByLoanIdAsync(loanId);
        public Task<List<LoanItem>> GetActiveBorrowedItemsAsync() => _loanRepository.ListActiveBorrowedItemsAsync();

        public async Task<int> CreateLoanAsync(int memberId, int? employeeId, IEnumerable<int> bookCopyIds, DateTime? customDueDate, string? notes)
        {
            if (memberId <= 0) throw new ArgumentException("Vui lòng chọn độc giả mượn sách.");

            var copyList = bookCopyIds.Distinct().Where(x => x > 0).ToList();
            if (copyList.Count == 0)
                throw new ArgumentException("Vui lòng chọn ít nhất 1 bản sao sách để lập phiếu mượn.");

            var member = await _memberRepository.GetAsync(memberId)
                ?? throw new KeyNotFoundException($"Không tìm thấy độc giả mã #{memberId}.");

            if (member.MemberStatus != "Active")
                throw new InvalidOperationException($"Thẻ độc giả '{member.FullName}' đang ở trạng thái '{member.MemberStatus}', không thể mượn sách.");

            if (member.ExpiredAt.HasValue && member.ExpiredAt.Value.Date < DateTime.Today)
                throw new InvalidOperationException($"Thẻ độc giả '{member.FullName}' đã hết hạn vào ngày {member.ExpiredAt.Value:dd/MM/yyyy}.");

            var memberType = await _memberTypeRepository.GetAsync(member.MemberTypeId);
            var maxLoans = memberType?.MaxActiveLoans ?? 3;
            var loanDays = memberType?.LoanPeriodDays ?? 14;

            var activeBorrowed = await _loanRepository.CountActiveBorrowedByMemberAsync(memberId);
            if (activeBorrowed + copyList.Count > maxLoans)
                throw new InvalidOperationException(
                    $"Độc giả '{member.FullName}' đang mượn {activeBorrowed} quyển. Hạn mức tối đa là {maxLoans} quyển, không thể mượn thêm {copyList.Count} quyển.");

            var now = DateTime.Now;
            var dueAt = customDueDate.HasValue && customDueDate.Value.Date >= now.Date
                ? customDueDate.Value.Date.AddHours(23).AddMinutes(59)
                : now.AddDays(loanDays);

            var loan = new Loan
            {
                LoanCode = $"LN-{now:yyyyMMdd-HHmmss}-{Random.Shared.Next(10, 99)}",
                MemberId = memberId,
                EmployeeId = employeeId > 0 ? employeeId : null,
                BorrowedAt = now,
                LoanStatus = "Active",
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };

            var items = copyList.Select(copyId => new LoanItem
            {
                BookCopyId = copyId,
                DueAt = dueAt,
                ItemStatus = "Borrowed"
            }).ToList();

            return await _loanRepository.CreateLoanWithItemsAsync(loan, items);
        }

        public async Task<bool> ReturnItemAsync(int loanItemId, string itemStatus, string? returnCondition, string? notes)
        {
            if (loanItemId <= 0) throw new ArgumentException("Mã chi tiết phiếu mượn không hợp lệ.");

            var normalizedStatus = itemStatus == "Lost" ? "Lost" : "Returned";
            var normalizedCondition = string.IsNullOrWhiteSpace(returnCondition) || !ValidReturnConditions.Contains(returnCondition)
                ? (normalizedStatus == "Lost" ? null : "Good")
                : returnCondition;

            var ok = await _loanRepository.ReturnLoanItemAsync(loanItemId, normalizedStatus, normalizedCondition, notes);
            if (!ok)
                throw new InvalidOperationException("Không thể cập nhật trạng thái trả sách (mục này có thể đã được trả trước đó).");

            return true;
        }

        public async Task<bool> CancelLoanAsync(int loanId)
        {
            if (loanId <= 0) throw new ArgumentException("Mã phiếu mượn không hợp lệ.");
            return await _loanRepository.CancelLoanAsync(loanId);
        }
    }
}
