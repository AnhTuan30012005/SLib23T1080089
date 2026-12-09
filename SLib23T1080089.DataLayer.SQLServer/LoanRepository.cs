using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    public class LoanRepository : BaseDAL, ILoanRepository
    {
        public LoanRepository() : base() { }
        public LoanRepository(string connectionString) : base(connectionString) { }

        public async Task<List<Loan>> ListAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<Loan>("SELECT * FROM dbo.Loans ORDER BY BorrowedAt DESC, LoanId DESC;");
            return result.AsList();
        }

        public async Task<Loan?> GetAsync(int loanId)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Loan>("SELECT * FROM dbo.Loans WHERE LoanId = @LoanId;", new { LoanId = loanId });
        }

        public async Task<List<LoanItem>> ListItemsByLoanIdAsync(int loanId)
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<LoanItem>(
                "SELECT * FROM dbo.LoanItems WHERE LoanId = @LoanId ORDER BY LoanItemId;",
                new { LoanId = loanId });
            return result.AsList();
        }

        public async Task<List<LoanItem>> ListActiveBorrowedItemsAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<LoanItem>(
                "SELECT * FROM dbo.LoanItems WHERE ItemStatus = 'Borrowed' AND ReturnedAt IS NULL ORDER BY DueAt ASC;");
            return result.AsList();
        }

        public async Task<int> CountActiveBorrowedByMemberAsync(int memberId)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.LoanItems li
                INNER JOIN dbo.Loans l ON l.LoanId = li.LoanId
                WHERE l.MemberId = @MemberId
                  AND l.LoanStatus = 'Active'
                  AND li.ItemStatus = 'Borrowed'
                  AND li.ReturnedAt IS NULL;";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, new { MemberId = memberId });
        }

        public async Task<int> CreateLoanWithItemsAsync(Loan loan, IEnumerable<LoanItem> items)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                const string insertLoanSql = @"
                    INSERT INTO dbo.Loans (LoanCode, MemberId, EmployeeId, BorrowedAt, LoanStatus, Notes)
                    VALUES (@LoanCode, @MemberId, @EmployeeId, @BorrowedAt, @LoanStatus, @Notes);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var loanId = await conn.ExecuteScalarAsync<int>(insertLoanSql, loan, tx);

                foreach (var item in items)
                {
                    var currentStatus = await conn.ExecuteScalarAsync<string?>(
                        "SELECT CopyStatus FROM dbo.BookCopies WHERE BookCopyId = @BookCopyId;",
                        new { item.BookCopyId }, tx);

                    if (!string.Equals(currentStatus, "Available", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException($"Bản sao sách mã #{item.BookCopyId} hiện không sẵn sàng để mượn (trạng thái: {currentStatus ?? "không tồn tại"}).");

                    item.LoanId = loanId;
                    item.ItemStatus = "Borrowed";
                    item.ReturnedAt = null;
                    item.ReturnCondition = null;

                    await conn.ExecuteAsync(@"
                        INSERT INTO dbo.LoanItems (LoanId, BookCopyId, DueAt, ReturnedAt, ItemStatus, ReturnCondition, Notes)
                        VALUES (@LoanId, @BookCopyId, @DueAt, NULL, 'Borrowed', NULL, @Notes);", item, tx);

                    await conn.ExecuteAsync(
                        "UPDATE dbo.BookCopies SET CopyStatus = 'OnLoan' WHERE BookCopyId = @BookCopyId;",
                        new { item.BookCopyId }, tx);
                }

                tx.Commit();
                return loanId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<bool> ReturnLoanItemAsync(int loanItemId, string itemStatus, string? returnCondition, string? notes)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                var item = await conn.QueryFirstOrDefaultAsync<LoanItem>(
                    "SELECT * FROM dbo.LoanItems WHERE LoanItemId = @LoanItemId;",
                    new { LoanItemId = loanItemId }, tx);

                if (item == null || item.ItemStatus != "Borrowed")
                    return false;

                var returnedAt = DateTime.Now;
                await conn.ExecuteAsync(@"
                    UPDATE dbo.LoanItems
                    SET ItemStatus = @ItemStatus,
                        ReturnedAt = @ReturnedAt,
                        ReturnCondition = @ReturnCondition,
                        Notes = COALESCE(@Notes, Notes)
                    WHERE LoanItemId = @LoanItemId;",
                    new
                    {
                        LoanItemId = loanItemId,
                        ItemStatus = itemStatus,
                        ReturnedAt = returnedAt,
                        ReturnCondition = returnCondition,
                        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
                    }, tx);

                var newCopyStatus = itemStatus == "Lost" ? "Lost" : "Available";
                await conn.ExecuteAsync(@"
                    UPDATE dbo.BookCopies
                    SET CopyStatus = @CopyStatus,
                        CopyCondition = COALESCE(@ReturnCondition, CopyCondition)
                    WHERE BookCopyId = @BookCopyId;",
                    new { item.BookCopyId, CopyStatus = newCopyStatus, ReturnCondition = returnCondition }, tx);

                var remaining = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM dbo.LoanItems WHERE LoanId = @LoanId AND ItemStatus = 'Borrowed';",
                    new { item.LoanId }, tx);

                if (remaining == 0)
                {
                    await conn.ExecuteAsync(
                        "UPDATE dbo.Loans SET LoanStatus = 'Completed' WHERE LoanId = @LoanId AND LoanStatus = 'Active';",
                        new { item.LoanId }, tx);
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<bool> CancelLoanAsync(int loanId)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                var borrowedCopies = (await conn.QueryAsync<int>(
                    "SELECT BookCopyId FROM dbo.LoanItems WHERE LoanId = @LoanId AND ItemStatus = 'Borrowed';",
                    new { LoanId = loanId }, tx)).AsList();

                await conn.ExecuteAsync(
                    "UPDATE dbo.LoanItems SET ItemStatus = 'Returned', ReturnedAt = @Now, Notes = COALESCE(Notes, N'Hủy phiếu mượn') WHERE LoanId = @LoanId AND ItemStatus = 'Borrowed';",
                    new { LoanId = loanId, Now = DateTime.Now }, tx);

                foreach (var copyId in borrowedCopies)
                {
                    await conn.ExecuteAsync(
                        "UPDATE dbo.BookCopies SET CopyStatus = 'Available' WHERE BookCopyId = @BookCopyId;",
                        new { BookCopyId = copyId }, tx);
                }

                var rows = await conn.ExecuteAsync(
                    "UPDATE dbo.Loans SET LoanStatus = 'Cancelled' WHERE LoanId = @LoanId;",
                    new { LoanId = loanId }, tx);

                tx.Commit();
                return rows > 0;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
