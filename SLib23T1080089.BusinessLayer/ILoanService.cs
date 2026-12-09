using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    public interface ILoanService
    {
        Task<List<Loan>> GetAllLoansAsync();
        Task<Loan> GetLoanByIdAsync(int loanId);
        Task<List<LoanItem>> GetLoanItemsAsync(int loanId);
        Task<List<LoanItem>> GetActiveBorrowedItemsAsync();
        Task<int> CreateLoanAsync(int memberId, int? employeeId, IEnumerable<int> bookCopyIds, DateTime? customDueDate, string? notes);
        Task<bool> ReturnItemAsync(int loanItemId, string itemStatus, string? returnCondition, string? notes);
        Task<bool> CancelLoanAsync(int loanId);
    }
}
