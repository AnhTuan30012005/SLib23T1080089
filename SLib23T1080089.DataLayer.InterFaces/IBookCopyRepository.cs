using SLib23T1080089.Models.Entities;
using SLib23T1080089.Models.ViewModels;

namespace SLib23T1080089.DataLayer.Interfaces
{
    public interface IBookCopyRepository : ICommonRepository<BookCopy>
    {
        Task<List<BookCopy>> ListByBookIdAsync(int bookId);
        Task<List<BookCopy>> ListAvailableAsync();
        Task<bool> BarcodeExistsAsync(string barcode, int? excludeCopyId = null);
        Task<bool> UpdateStatusAsync(int bookCopyId, string copyStatus, string? copyCondition = null);

        Task<List<BookCopy>> AddBatchWithAutoBarcodesAsync(
            int bookId,
            int quantity,
            int? locationId,
            DateTime? acquisitionDate,
            decimal? acquisitionPrice,
            string copyCondition,
            string? notes);

        Task<int> BulkUpdateLocationAsync(int bookId, IEnumerable<int> copyIds, int? locationId);
        Task<(int UpdatedCount, int SkippedOnLoanCount)> BulkUpdateStatusAsync(int bookId, IEnumerable<int> copyIds, string copyStatus);
        Task<int> BulkUpdateConditionAsync(int bookId, IEnumerable<int> copyIds, string copyCondition);
        Task<(int DeletedCount, int SkippedInUseCount)> BulkDeleteAsync(int bookId, IEnumerable<int> copyIds);

        Task<HashSet<int>> GetInUseCopyIdsAsync(IEnumerable<int> copyIds);
        Task<List<BookCopyLoanHistoryItem>> GetLoanHistoryByCopyIdAsync(int bookCopyId);
    }
}
