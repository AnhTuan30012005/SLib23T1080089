using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;
using SLib23T1080089.Models.ViewModels;

namespace SLib23T1080089.DataLayer.SQLServer
{
    public class BookRepository : BaseDAL, IBookRepository
    {
        public BookRepository() : base() { }
        public BookRepository(string connectionString) : base(connectionString) { }

        public async Task<List<Book>> ListAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<Book>("SELECT * FROM dbo.Books ORDER BY BookId DESC;");
            return result.AsList();
        }

        public async Task<BookSearchResult> SearchAsync(int? categoryId, int? publisherId, int? languageId, string? searchTerm, int page = 1, int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var trimmedTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();
            var searchPattern = trimmedTerm == null ? null : $"%{trimmedTerm}%";
            int? validCatId = categoryId > 0 ? categoryId : null;
            int? validPubId = publisherId > 0 ? publisherId : null;
            int? validLangId = languageId > 0 ? languageId : null;

            const string whereClause = @"
                WHERE (@CategoryId IS NULL OR EXISTS (
                          SELECT 1 FROM dbo.BookCategories bc
                          WHERE bc.BookId = b.BookId AND bc.CategoryId = @CategoryId))
                  AND (@PublisherId IS NULL OR b.PublisherId = @PublisherId)
                  AND (@LanguageId IS NULL OR b.LanguageId = @LanguageId)
                  AND (@SearchPattern IS NULL
                       OR b.Title LIKE @SearchPattern
                       OR b.Subtitle LIKE @SearchPattern
                       OR b.ISBN LIKE @SearchPattern
                       OR EXISTS (
                           SELECT 1
                           FROM dbo.BookAuthors ba
                           INNER JOIN dbo.Authors a ON ba.AuthorId = a.AuthorId
                           WHERE ba.BookId = b.BookId AND a.AuthorName LIKE @SearchPattern))";

            string countSql = $"SELECT COUNT(1) FROM dbo.Books b {whereClause};";

            string dataSql = $@"
                SELECT b.*,
                       p.PublisherName,
                       l.LanguageName,
                       ISNULL((SELECT COUNT(1) FROM dbo.BookCopies cp WHERE cp.BookId = b.BookId), 0) AS TotalCopies,
                       ISNULL((SELECT COUNT(1) FROM dbo.BookCopies cp WHERE cp.BookId = b.BookId AND cp.CopyStatus = 'Available'), 0) AS AvailableCopies
                FROM dbo.Books b
                LEFT JOIN dbo.Publishers p ON b.PublisherId = p.PublisherId
                LEFT JOIN dbo.Languages l ON b.LanguageId = l.LanguageId
                {whereClause}
                ORDER BY b.BookId DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            var param = new
            {
                CategoryId = validCatId,
                PublisherId = validPubId,
                LanguageId = validLangId,
                SearchPattern = searchPattern,
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            };

            using var conn = GetConnection();
            var totalCount = await conn.ExecuteScalarAsync<int>(countSql, param);
            var totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / pageSize));
            if (page > totalPages)
            {
                page = totalPages;
                param = new
                {
                    CategoryId = validCatId,
                    PublisherId = validPubId,
                    LanguageId = validLangId,
                    SearchPattern = searchPattern,
                    Offset = (page - 1) * pageSize,
                    PageSize = pageSize
                };
            }

            var items = (await conn.QueryAsync<BookListItem>(dataSql, param)).AsList();

            if (items.Count > 0)
            {
                var bookIds = items.Select(i => i.BookId).ToArray();

                var authorRows = await conn.QueryAsync<(int BookId, string AuthorName)>(@"
                    SELECT ba.BookId, a.AuthorName
                    FROM dbo.BookAuthors ba
                    INNER JOIN dbo.Authors a ON ba.AuthorId = a.AuthorId
                    WHERE ba.BookId IN @BookIds
                    ORDER BY ba.BookId, ba.AuthorOrder, a.AuthorName;",
                    new { BookIds = bookIds });

                var authorMap = authorRows
                    .GroupBy(r => r.BookId)
                    .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.AuthorName)));

                var categoryRows = await conn.QueryAsync<(int BookId, string CategoryName)>(@"
                    SELECT bc.BookId, c.CategoryName
                    FROM dbo.BookCategories bc
                    INNER JOIN dbo.Categories c ON bc.CategoryId = c.CategoryId
                    WHERE bc.BookId IN @BookIds
                    ORDER BY bc.BookId, c.CategoryName;",
                    new { BookIds = bookIds });

                var categoryMap = categoryRows
                    .GroupBy(r => r.BookId)
                    .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.CategoryName)));

                foreach (var item in items)
                {
                    if (authorMap.TryGetValue(item.BookId, out var authors))
                        item.AuthorNames = authors;
                    if (categoryMap.TryGetValue(item.BookId, out var cats))
                        item.CategoryNames = cats;
                }
            }

            return new BookSearchResult
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                CategoryId = validCatId,
                PublisherId = validPubId,
                LanguageId = validLangId,
                SearchTerm = trimmedTerm
            };
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            const string sql = @"
                UPDATE dbo.Books
                SET IsActive = 0,
                    UpdatedAt = @UpdatedAt
                WHERE BookId = @Id;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTime.Now }) > 0;
        }

        public async Task<Book?> GetAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Book>("SELECT * FROM dbo.Books WHERE BookId = @Id;", new { Id = id });
        }

        public async Task<int> AddAsync(Book data)
        {
            const string sql = @"
                INSERT INTO dbo.Books
                    (ISBN, Title, Subtitle, PublisherId, LanguageId, PublicationYear, Edition, Description, PageCount, CoverImagePath, IsActive, CreatedAt, UpdatedAt)
                VALUES
                    (@ISBN, @Title, @Subtitle, @PublisherId, @LanguageId, @PublicationYear, @Edition, @Description, @PageCount, @CoverImagePath, @IsActive, @CreatedAt, @UpdatedAt);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Book data)
        {
            const string sql = @"
                UPDATE dbo.Books
                SET ISBN = @ISBN,
                    Title = @Title,
                    Subtitle = @Subtitle,
                    PublisherId = @PublisherId,
                    LanguageId = @LanguageId,
                    PublicationYear = @PublicationYear,
                    Edition = @Edition,
                    Description = @Description,
                    PageCount = @PageCount,
                    CoverImagePath = @CoverImagePath,
                    IsActive = @IsActive,
                    UpdatedAt = @UpdatedAt
                WHERE BookId = @BookId;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                await conn.ExecuteAsync("DELETE FROM dbo.BookAuthors WHERE BookId = @Id;", new { Id = id }, tx);
                await conn.ExecuteAsync("DELETE FROM dbo.BookCategories WHERE BookId = @Id;", new { Id = id }, tx);
                var rows = await conn.ExecuteAsync("DELETE FROM dbo.Books WHERE BookId = @Id;", new { Id = id }, tx);
                tx.Commit();
                return rows > 0;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<bool> InUserAsync(int id)
        {
            using var conn = GetConnection();
            var count = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM dbo.BookCopies WHERE BookId = @Id;", new { Id = id });
            return count > 0;
        }

        public Task<bool> InUseAsync(int id) => InUserAsync(id);

        public async Task<List<int>> GetAuthorIdsByBookAsync(int bookId)
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<int>(
                "SELECT AuthorId FROM dbo.BookAuthors WHERE BookId = @BookId ORDER BY AuthorOrder;",
                new { BookId = bookId });
            return result.AsList();
        }

        public async Task<List<int>> GetCategoryIdsByBookAsync(int bookId)
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<int>(
                "SELECT CategoryId FROM dbo.BookCategories WHERE BookId = @BookId;",
                new { BookId = bookId });
            return result.AsList();
        }

        public async Task SaveBookRelationsAsync(int bookId, IEnumerable<int> authorIds, IEnumerable<int> categoryIds)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                await conn.ExecuteAsync("DELETE FROM dbo.BookAuthors WHERE BookId = @BookId;", new { BookId = bookId }, tx);
                short order = 1;
                foreach (var authorId in authorIds.Distinct().Where(x => x > 0))
                {
                    await conn.ExecuteAsync(
                        "INSERT INTO dbo.BookAuthors (BookId, AuthorId, AuthorOrder) VALUES (@BookId, @AuthorId, @AuthorOrder);",
                        new { BookId = bookId, AuthorId = authorId, AuthorOrder = order++ }, tx);
                }

                await conn.ExecuteAsync("DELETE FROM dbo.BookCategories WHERE BookId = @BookId;", new { BookId = bookId }, tx);
                foreach (var categoryId in categoryIds.Distinct().Where(x => x > 0))
                {
                    await conn.ExecuteAsync(
                        "INSERT INTO dbo.BookCategories (BookId, CategoryId) VALUES (@BookId, @CategoryId);",
                        new { BookId = bookId, CategoryId = categoryId }, tx);
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.Books
                WHERE ISBN = @ISBN AND (@ExcludeBookId IS NULL OR BookId <> @ExcludeBookId);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, new { ISBN = isbn, ExcludeBookId = excludeBookId }) > 0;
        }
    }
}
