using SLib23T1080089.Models.Entities;
using SLib23T1080089.Models.ViewModels;

namespace SLib23T1080089.BusinessLayer
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooksAsync();
        Task<BookSearchResult> SearchBooksAsync(int? categoryId, int? publisherId, int? languageId, string? searchTerm, int page = 1, int pageSize = 10);
        Task<Book> GetBookByIdAsync(int bookId);
        Task<List<int>> GetAuthorIdsByBookAsync(int bookId);
        Task<List<int>> GetCategoryIdsByBookAsync(int bookId);
        Task<int> AddBookAsync(Book book, IEnumerable<int>? authorIds = null, IEnumerable<int>? categoryIds = null);
        Task<bool> UpdateBookAsync(Book book, IEnumerable<int>? authorIds = null, IEnumerable<int>? categoryIds = null);
        Task<bool> DeleteBookAsync(int bookId);

        Task<List<BookCopy>> GetAllCopiesAsync();
        Task<List<BookCopy>> GetCopiesByBookIdAsync(int bookId);
        Task<List<BookCopy>> GetAvailableCopiesAsync();
        Task<BookCopy> GetCopyByIdAsync(int bookCopyId);
        Task<int> AddCopyAsync(BookCopy copy);
        Task<List<BookCopy>> AddCopiesBatchAsync(int bookId, int quantity, int? locationId, DateTime? acquisitionDate, decimal? acquisitionPrice, string copyCondition, string? notes);
        Task<bool> UpdateCopyAsync(BookCopy copy);
        Task<bool> DeleteCopyAsync(int bookCopyId);

        Task<int> BulkUpdateCopiesLocationAsync(int bookId, IEnumerable<int> copyIds, int? locationId);
        Task<(int UpdatedCount, int SkippedOnLoanCount)> BulkUpdateCopiesStatusAsync(int bookId, IEnumerable<int> copyIds, string copyStatus);
        Task<int> BulkUpdateCopiesConditionAsync(int bookId, IEnumerable<int> copyIds, string copyCondition);
        Task<(int DeletedCount, int SkippedInUseCount)> BulkDeleteCopiesAsync(int bookId, IEnumerable<int> copyIds);

        Task<HashSet<int>> GetInUseCopyIdsAsync(IEnumerable<int> copyIds);
        Task<List<BookCopyLoanHistoryItem>> GetCopyLoanHistoryAsync(int bookCopyId);
    }
}
