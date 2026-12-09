using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    public interface ILoanRepository
    {
        Task<List<Loan>> ListAsync();
        Task<Loan?> GetAsync(int loanId);
        Task<List<LoanItem>> ListItemsByLoanIdAsync(int loanId);
        Task<List<LoanItem>> ListActiveBorrowedItemsAsync();
        Task<int> CountActiveBorrowedByMemberAsync(int memberId);
        Task<int> CreateLoanWithItemsAsync(Loan loan, IEnumerable<LoanItem> items);
        Task<bool> ReturnLoanItemAsync(int loanItemId, string itemStatus, string? returnCondition, string? notes);
        Task<bool> CancelLoanAsync(int loanId);
    }
}
