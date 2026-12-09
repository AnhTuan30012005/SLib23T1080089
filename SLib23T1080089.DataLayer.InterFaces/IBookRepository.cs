using SLib23T1080089.Models.Entities;
using SLib23T1080089.Models.ViewModels;

namespace SLib23T1080089.DataLayer.Interfaces
{
    public interface IBookRepository : ICommonRepository<Book>
    {
        Task<BookSearchResult> SearchAsync(int? categoryId, int? publisherId, int? languageId, string? searchTerm, int page = 1, int pageSize = 10);
        Task<bool> SoftDeleteAsync(int id);
        Task<List<int>> GetAuthorIdsByBookAsync(int bookId);
        Task<List<int>> GetCategoryIdsByBookAsync(int bookId);
        Task SaveBookRelationsAsync(int bookId, IEnumerable<int> authorIds, IEnumerable<int> categoryIds);
        Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null);
    }
}
