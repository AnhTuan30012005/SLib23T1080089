using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;
using SLib23T1080089.Models.ViewModels;

namespace SLib23T1080089.DataLayer.SQLServer
{
    public class BookCopyRepository : BaseDAL, IBookCopyRepository
    {
        public BookCopyRepository() : base() { }
        public BookCopyRepository(string connectionString) : base(connectionString) { }

        public async Task<List<BookCopy>> ListAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<BookCopy>("SELECT * FROM dbo.BookCopies ORDER BY BookCopyId DESC;");
            return result.AsList();
        }

        public async Task<List<BookCopy>> ListByBookIdAsync(int bookId)
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<BookCopy>(
                "SELECT * FROM dbo.BookCopies WHERE BookId = @BookId ORDER BY Barcode, BookCopyId;",
                new { BookId = bookId });
            return result.AsList();
        }

        public async Task<List<BookCopy>> ListAvailableAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<BookCopy>(
                "SELECT * FROM dbo.BookCopies WHERE CopyStatus = 'Available' ORDER BY Barcode;");
            return result.AsList();
        }

        public async Task<BookCopy?> GetAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<BookCopy>(
                "SELECT * FROM dbo.BookCopies WHERE BookCopyId = @Id;", new { Id = id });
        }

        public async Task<int> AddAsync(BookCopy data)
        {
            const string sql = @"
                INSERT INTO dbo.BookCopies
                    (BookId, Barcode, LocationId, AcquisitionDate, AcquisitionPrice, CopyCondition, CopyStatus, Notes)
                VALUES
                    (@BookId, @Barcode, @LocationId, @AcquisitionDate, @AcquisitionPrice, @CopyCondition, @CopyStatus, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(BookCopy data)
        {
            const string sql = @"
                UPDATE dbo.BookCopies
                SET LocationId = @LocationId,
                    AcquisitionDate = @AcquisitionDate,
                    AcquisitionPrice = @AcquisitionPrice,
                    CopyCondition = @CopyCondition,
                    CopyStatus = @CopyStatus,
                    Notes = @Notes
                WHERE BookCopyId = @BookCopyId;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> UpdateStatusAsync(int bookCopyId, string copyStatus, string? copyCondition = null)
        {
            const string sql = @"
                UPDATE dbo.BookCopies
                SET CopyStatus = @CopyStatus,
                    CopyCondition = COALESCE(@CopyCondition, CopyCondition)
                WHERE BookCopyId = @BookCopyId;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, new { BookCopyId = bookCopyId, CopyStatus = copyStatus, CopyCondition = copyCondition }) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.ExecuteAsync("DELETE FROM dbo.BookCopies WHERE BookCopyId = @Id;", new { Id = id }) > 0;
        }

        public async Task<bool> InUserAsync(int id)
        {
            using var conn = GetConnection();
            var count = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM dbo.LoanItems WHERE BookCopyId = @Id;", new { Id = id });
            return count > 0;
        }

        public Task<bool> InUseAsync(int id) => InUserAsync(id);

        public async Task<bool> BarcodeExistsAsync(string barcode, int? excludeCopyId = null)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.BookCopies
                WHERE Barcode = @Barcode AND (@ExcludeCopyId IS NULL OR BookCopyId <> @ExcludeCopyId);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, new { Barcode = barcode, ExcludeCopyId = excludeCopyId }) > 0;
        }

        public async Task<List<BookCopy>> AddBatchWithAutoBarcodesAsync(
            int bookId,
            int quantity,
            int? locationId,
            DateTime? acquisitionDate,
            decimal? acquisitionPrice,
            string copyCondition,
            string? notes)
        {
            var created = new List<BookCopy>(quantity);
            var prefix = $"BC-{bookId:D4}-";

            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                // Khóa phạm vi để sinh mã không trùng ngay cả khi đồng thời nhiều phiên tạo
                var existingBarcodes = (await conn.QueryAsync<string>(
                    "SELECT Barcode FROM dbo.BookCopies WITH (UPDLOCK, HOLDLOCK) WHERE BookId = @BookId OR Barcode LIKE @PrefixPattern;",
                    new { BookId = bookId, PrefixPattern = prefix + "%" }, tx)).AsList();

                int nextSeq = existingBarcodes.Count(b => !b.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
                foreach (var code in existingBarcodes)
                {
                    if (code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(code[prefix.Length..], out int seq) &&
                        seq > nextSeq)
                    {
                        nextSeq = seq;
                    }
                }

                const string insertSql = @"
                    INSERT INTO dbo.BookCopies
                        (BookId, Barcode, LocationId, AcquisitionDate, AcquisitionPrice, CopyCondition, CopyStatus, Notes)
                    VALUES
                        (@BookId, @Barcode, @LocationId, @AcquisitionDate, @AcquisitionPrice, @CopyCondition, @CopyStatus, @Notes);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                for (int i = 0; i < quantity; i++)
                {
                    string candidate;
                    do
                    {
                        nextSeq++;
                        candidate = $"{prefix}{nextSeq:D4}";
                        var exists = await conn.ExecuteScalarAsync<int>(
                            "SELECT COUNT(1) FROM dbo.BookCopies WHERE Barcode = @Barcode;",
                            new { Barcode = candidate }, tx) > 0;
                        if (!exists) break;
                    }
                    while (true);

                    var copy = new BookCopy
                    {
                        BookId = bookId,
                        Barcode = candidate,
                        LocationId = locationId,
                        AcquisitionDate = acquisitionDate,
                        AcquisitionPrice = acquisitionPrice,
                        CopyCondition = copyCondition,
                        CopyStatus = "Available",
                        Notes = notes
                    };

                    copy.BookCopyId = await conn.ExecuteScalarAsync<int>(insertSql, copy, tx);
                    created.Add(copy);
                }

                tx.Commit();
                return created;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<int> BulkUpdateLocationAsync(int bookId, IEnumerable<int> copyIds, int? locationId)
        {
            var ids = copyIds.Distinct().Where(x => x > 0).ToArray();
            if (ids.Length == 0) return 0;

            const string sql = @"
                UPDATE dbo.BookCopies
                SET LocationId = @LocationId
                WHERE BookId = @BookId AND BookCopyId IN @Ids;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, new { BookId = bookId, Ids = ids, LocationId = locationId });
        }

        public async Task<(int UpdatedCount, int SkippedOnLoanCount)> BulkUpdateStatusAsync(int bookId, IEnumerable<int> copyIds, string copyStatus)
        {
            var ids = copyIds.Distinct().Where(x => x > 0).ToArray();
            if (ids.Length == 0) return (0, 0);

            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                var skipped = await conn.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM dbo.BookCopies
                    WHERE BookId = @BookId AND BookCopyId IN @Ids AND CopyStatus = 'OnLoan';",
                    new { BookId = bookId, Ids = ids }, tx);

                var updated = await conn.ExecuteAsync(@"
                    UPDATE dbo.BookCopies
                    SET CopyStatus = @CopyStatus
                    WHERE BookId = @BookId AND BookCopyId IN @Ids AND CopyStatus <> 'OnLoan';",
                    new { BookId = bookId, Ids = ids, CopyStatus = copyStatus }, tx);

                tx.Commit();
                return (updated, skipped);
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<int> BulkUpdateConditionAsync(int bookId, IEnumerable<int> copyIds, string copyCondition)
        {
            var ids = copyIds.Distinct().Where(x => x > 0).ToArray();
            if (ids.Length == 0) return 0;

            const string sql = @"
                UPDATE dbo.BookCopies
                SET CopyCondition = @CopyCondition
                WHERE BookId = @BookId AND BookCopyId IN @Ids;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, new { BookId = bookId, Ids = ids, CopyCondition = copyCondition });
        }

        public async Task<(int DeletedCount, int SkippedInUseCount)> BulkDeleteAsync(int bookId, IEnumerable<int> copyIds)
        {
            var ids = copyIds.Distinct().Where(x => x > 0).ToArray();
            if (ids.Length == 0) return (0, 0);

            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                var blocked = await conn.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM dbo.BookCopies bc
                    WHERE bc.BookId = @BookId
                      AND bc.BookCopyId IN @Ids
                      AND (bc.CopyStatus = 'OnLoan' OR EXISTS (SELECT 1 FROM dbo.LoanItems li WHERE li.BookCopyId = bc.BookCopyId));",
                    new { BookId = bookId, Ids = ids }, tx);

                var deleted = await conn.ExecuteAsync(@"
                    DELETE FROM dbo.BookCopies
                    WHERE BookId = @BookId
                      AND BookCopyId IN @Ids
                      AND CopyStatus <> 'OnLoan'
                      AND NOT EXISTS (SELECT 1 FROM dbo.LoanItems li WHERE li.BookCopyId = dbo.BookCopies.BookCopyId);",
                    new { BookId = bookId, Ids = ids }, tx);

                tx.Commit();
                return (deleted, blocked);
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<HashSet<int>> GetInUseCopyIdsAsync(IEnumerable<int> copyIds)
        {
            var ids = copyIds.Distinct().Where(x => x > 0).ToArray();
            if (ids.Length == 0) return [];

            using var conn = GetConnection();
            var used = await conn.QueryAsync<int>(
                "SELECT DISTINCT BookCopyId FROM dbo.LoanItems WHERE BookCopyId IN @Ids;",
                new { Ids = ids });
            return used.ToHashSet();
        }

        public async Task<List<BookCopyLoanHistoryItem>> GetLoanHistoryByCopyIdAsync(int bookCopyId)
        {
            const string sql = @"
                SELECT li.LoanItemId,
                       li.LoanId,
                       l.LoanCode,
                       m.MemberCode,
                       m.FullName AS MemberName,
                       l.BorrowedAt,
                       li.DueAt,
                       li.ReturnedAt,
                       li.ItemStatus,
                       li.ReturnCondition,
                       li.Notes
                FROM dbo.LoanItems li
                INNER JOIN dbo.Loans l ON l.LoanId = li.LoanId
                INNER JOIN dbo.Members m ON m.MemberId = l.MemberId
                WHERE li.BookCopyId = @BookCopyId
                ORDER BY l.BorrowedAt DESC, li.LoanItemId DESC;";

            using var conn = GetConnection();
            var result = await conn.QueryAsync<BookCopyLoanHistoryItem>(sql, new { BookCopyId = bookCopyId });
            return result.AsList();
        }
    }
}
