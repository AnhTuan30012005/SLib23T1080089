using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;
using SLib23T1080089.Models.ViewModels;

namespace SLib23T1080089.BusinessLayer
{
    public class BookService(IBookRepository _bookRepository, IBookCopyRepository _bookCopyRepository) : IBookService
    {
        private static readonly HashSet<string> ValidConditions = ["New", "Good", "Fair", "Damaged"];
        private static readonly HashSet<string> ValidStatuses = ["Available", "OnLoan", "Reserved", "Lost", "Withdrawn"];
        private static readonly HashSet<string> ValidManualStatuses = ["Available", "Reserved", "Lost", "Withdrawn"];

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.ListAsync() ?? [];
        }

        public Task<BookSearchResult> SearchBooksAsync(int? categoryId, int? publisherId, int? languageId, string? searchTerm, int page = 1, int pageSize = 10)
        {
            return _bookRepository.SearchAsync(categoryId, publisherId, languageId, searchTerm, page, pageSize);
        }

        public async Task<Book> GetBookByIdAsync(int bookId)
        {
            if (bookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            var book = await _bookRepository.GetAsync(bookId);
            return book ?? throw new KeyNotFoundException($"Không tìm thấy đầu sách có mã #{bookId}.");
        }

        public Task<List<int>> GetAuthorIdsByBookAsync(int bookId) => _bookRepository.GetAuthorIdsByBookAsync(bookId);
        public Task<List<int>> GetCategoryIdsByBookAsync(int bookId) => _bookRepository.GetCategoryIdsByBookAsync(bookId);

        public async Task<int> AddBookAsync(Book book, IEnumerable<int>? authorIds = null, IEnumerable<int>? categoryIds = null)
        {
            ArgumentNullException.ThrowIfNull(book);
            await ValidateAndNormalizeBookAsync(book, null);
            book.CreatedAt = DateTime.Now;
            book.UpdatedAt = null;

            var newId = await _bookRepository.AddAsync(book);
            if (newId <= 0)
                throw new InvalidOperationException("Thêm mới đầu sách thất bại trong CSDL.");

            book.BookId = newId;
            await _bookRepository.SaveBookRelationsAsync(newId, authorIds ?? [], categoryIds ?? []);
            return newId;
        }

        public async Task<bool> UpdateBookAsync(Book book, IEnumerable<int>? authorIds = null, IEnumerable<int>? categoryIds = null)
        {
            ArgumentNullException.ThrowIfNull(book);
            if (book.BookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            var existing = await _bookRepository.GetAsync(book.BookId)
                ?? throw new KeyNotFoundException($"Không tìm thấy đầu sách mã #{book.BookId}.");

            await ValidateAndNormalizeBookAsync(book, book.BookId);
            book.CreatedAt = existing.CreatedAt;
            book.UpdatedAt = DateTime.Now;

            var updated = await _bookRepository.UpdateAsync(book);
            if (!updated)
                throw new InvalidOperationException("Cập nhật đầu sách thất bại.");

            await _bookRepository.SaveBookRelationsAsync(book.BookId, authorIds ?? [], categoryIds ?? []);
            return true;
        }

        public async Task<bool> DeleteBookAsync(int bookId)
        {
            if (bookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            _ = await _bookRepository.GetAsync(bookId)
                ?? throw new KeyNotFoundException($"Không tìm thấy đầu sách mã #{bookId}.");

            return await _bookRepository.SoftDeleteAsync(bookId);
        }

        public Task<List<BookCopy>> GetAllCopiesAsync() => _bookCopyRepository.ListAsync();
        public Task<List<BookCopy>> GetCopiesByBookIdAsync(int bookId) => _bookCopyRepository.ListByBookIdAsync(bookId);
        public Task<List<BookCopy>> GetAvailableCopiesAsync() => _bookCopyRepository.ListAvailableAsync();

        public async Task<BookCopy> GetCopyByIdAsync(int bookCopyId)
        {
            if (bookCopyId <= 0)
                throw new ArgumentException("Mã bản sao không hợp lệ.");

            return await _bookCopyRepository.GetAsync(bookCopyId)
                ?? throw new KeyNotFoundException($"Không tìm thấy bản sao mã #{bookCopyId}.");
        }

        public async Task<int> AddCopyAsync(BookCopy copy)
        {
            ArgumentNullException.ThrowIfNull(copy);
            if (copy.BookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            if (string.IsNullOrWhiteSpace(copy.Barcode))
            {
                var created = await AddCopiesBatchAsync(
                    copy.BookId,
                    1,
                    copy.LocationId,
                    copy.AcquisitionDate,
                    copy.AcquisitionPrice,
                    copy.CopyCondition,
                    copy.Notes);
                copy.Barcode = created[0].Barcode;
                copy.BookCopyId = created[0].BookCopyId;
                return copy.BookCopyId;
            }

            copy.Barcode = copy.Barcode.Trim().ToUpperInvariant();
            if (copy.Barcode.Length > 50)
                throw new ArgumentException("Mã vạch không được vượt quá 50 ký tự.");

            if (await _bookCopyRepository.BarcodeExistsAsync(copy.Barcode))
                throw new ArgumentException($"Mã vạch '{copy.Barcode}' đã tồn tại trong hệ thống.");

            if (copy.AcquisitionPrice.HasValue && copy.AcquisitionPrice.Value < 0)
                throw new ArgumentException("Đơn giá nhập không được âm.");

            if (!ValidConditions.Contains(copy.CopyCondition))
                copy.CopyCondition = "Good";
            if (!ValidStatuses.Contains(copy.CopyStatus))
                copy.CopyStatus = "Available";

            copy.Notes = string.IsNullOrWhiteSpace(copy.Notes) ? null : copy.Notes.Trim();
            return await _bookCopyRepository.AddAsync(copy);
        }

        public async Task<List<BookCopy>> AddCopiesBatchAsync(
            int bookId,
            int quantity,
            int? locationId,
            DateTime? acquisitionDate,
            decimal? acquisitionPrice,
            string copyCondition,
            string? notes)
        {
            if (bookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            _ = await _bookRepository.GetAsync(bookId)
                ?? throw new KeyNotFoundException($"Không tìm thấy đầu sách mã #{bookId}.");

            if (quantity <= 0 || quantity > 100)
                throw new ArgumentException("Số lượng bản sao nhập mỗi lần phải từ 1 đến 100 cuốn.");

            if (acquisitionPrice.HasValue && acquisitionPrice.Value < 0)
                throw new ArgumentException("Đơn giá nhập không được âm.");

            var normalizedCondition = ValidConditions.Contains(copyCondition) ? copyCondition : "Good";
            var normalizedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

            return await _bookCopyRepository.AddBatchWithAutoBarcodesAsync(
                bookId,
                quantity,
                locationId is > 0 ? locationId : null,
                acquisitionDate,
                acquisitionPrice,
                normalizedCondition,
                normalizedNotes);
        }

        public async Task<bool> UpdateCopyAsync(BookCopy copy)
        {
            ArgumentNullException.ThrowIfNull(copy);
            if (copy.BookCopyId <= 0)
                throw new ArgumentException("Mã bản sao không hợp lệ.");

            var existing = await _bookCopyRepository.GetAsync(copy.BookCopyId)
                ?? throw new KeyNotFoundException($"Không tìm thấy bản sao mã #{copy.BookCopyId}.");

            if (copy.AcquisitionPrice.HasValue && copy.AcquisitionPrice.Value < 0)
                throw new ArgumentException("Đơn giá nhập không được âm.");

            var targetStatus = string.IsNullOrWhiteSpace(copy.CopyStatus) ? existing.CopyStatus : copy.CopyStatus.Trim();
            if (existing.CopyStatus == "OnLoan")
            {
                if (!string.Equals(targetStatus, "OnLoan", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Bản sao '{existing.Barcode}' đang được bạn đọc mượn (OnLoan). Vui lòng thực hiện trả sách tại phân hệ Mượn/Trả.");
                targetStatus = "OnLoan";
            }
            else if (!ValidManualStatuses.Contains(targetStatus))
            {
                throw new ArgumentException("Trạng thái bản sao chỉ có thể đặt thành Available, Reserved, Lost hoặc Withdrawn.");
            }

            existing.LocationId = copy.LocationId is > 0 ? copy.LocationId : null;
            existing.AcquisitionDate = copy.AcquisitionDate;
            existing.AcquisitionPrice = copy.AcquisitionPrice;
            existing.CopyCondition = ValidConditions.Contains(copy.CopyCondition) ? copy.CopyCondition : existing.CopyCondition;
            existing.CopyStatus = targetStatus;
            existing.Notes = string.IsNullOrWhiteSpace(copy.Notes) ? null : copy.Notes.Trim();

            return await _bookCopyRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteCopyAsync(int bookCopyId)
        {
            if (bookCopyId <= 0)
                throw new ArgumentException("Mã bản sao không hợp lệ.");

            var copy = await _bookCopyRepository.GetAsync(bookCopyId)
                ?? throw new KeyNotFoundException($"Không tìm thấy bản sao mã #{bookCopyId}.");

            if (copy.CopyStatus == "OnLoan" || await _bookCopyRepository.InUseAsync(bookCopyId))
                throw new InvalidOperationException($"Không thể xóa bản sao '{copy.Barcode}' vì đã phát sinh lịch sử mượn trả.");

            return await _bookCopyRepository.DeleteAsync(bookCopyId);
        }

        public async Task<int> BulkUpdateCopiesLocationAsync(int bookId, IEnumerable<int> copyIds, int? locationId)
        {
            if (bookId <= 0) throw new ArgumentException("Mã đầu sách không hợp lệ.");
            var ids = copyIds?.Distinct().Where(x => x > 0).ToArray() ?? [];
            if (ids.Length == 0) throw new ArgumentException("Vui lòng chọn ít nhất một bản sao.");

            return await _bookCopyRepository.BulkUpdateLocationAsync(bookId, ids, locationId is > 0 ? locationId : null);
        }

        public async Task<(int UpdatedCount, int SkippedOnLoanCount)> BulkUpdateCopiesStatusAsync(int bookId, IEnumerable<int> copyIds, string copyStatus)
        {
            if (bookId <= 0) throw new ArgumentException("Mã đầu sách không hợp lệ.");
            var ids = copyIds?.Distinct().Where(x => x > 0).ToArray() ?? [];
            if (ids.Length == 0) throw new ArgumentException("Vui lòng chọn ít nhất một bản sao.");
            if (string.IsNullOrWhiteSpace(copyStatus) || !ValidManualStatuses.Contains(copyStatus.Trim()))
                throw new ArgumentException("Trạng thái cập nhật hàng loạt không hợp lệ (Available, Reserved, Lost, Withdrawn).");

            return await _bookCopyRepository.BulkUpdateStatusAsync(bookId, ids, copyStatus.Trim());
        }

        public async Task<int> BulkUpdateCopiesConditionAsync(int bookId, IEnumerable<int> copyIds, string copyCondition)
        {
            if (bookId <= 0) throw new ArgumentException("Mã đầu sách không hợp lệ.");
            var ids = copyIds?.Distinct().Where(x => x > 0).ToArray() ?? [];
            if (ids.Length == 0) throw new ArgumentException("Vui lòng chọn ít nhất một bản sao.");
            if (string.IsNullOrWhiteSpace(copyCondition) || !ValidConditions.Contains(copyCondition.Trim()))
                throw new ArgumentException("Tình trạng vật lý không hợp lệ.");

            return await _bookCopyRepository.BulkUpdateConditionAsync(bookId, ids, copyCondition.Trim());
        }

        public async Task<(int DeletedCount, int SkippedInUseCount)> BulkDeleteCopiesAsync(int bookId, IEnumerable<int> copyIds)
        {
            if (bookId <= 0) throw new ArgumentException("Mã đầu sách không hợp lệ.");
            var ids = copyIds?.Distinct().Where(x => x > 0).ToArray() ?? [];
            if (ids.Length == 0) throw new ArgumentException("Vui lòng chọn ít nhất một bản sao.");

            return await _bookCopyRepository.BulkDeleteAsync(bookId, ids);
        }

        public Task<HashSet<int>> GetInUseCopyIdsAsync(IEnumerable<int> copyIds) => _bookCopyRepository.GetInUseCopyIdsAsync(copyIds);

        public async Task<List<BookCopyLoanHistoryItem>> GetCopyLoanHistoryAsync(int bookCopyId)
        {
            if (bookCopyId <= 0) throw new ArgumentException("Mã bản sao không hợp lệ.");
            return await _bookCopyRepository.GetLoanHistoryByCopyIdAsync(bookCopyId);
        }

        private async Task ValidateAndNormalizeBookAsync(Book book, int? excludeBookId)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Nhan đề sách không được để trống.");

            book.Title = book.Title.Trim();
            if (book.Title.Length > 300)
                throw new ArgumentException("Nhan đề sách không được vượt quá 300 ký tự.");

            book.Subtitle = string.IsNullOrWhiteSpace(book.Subtitle) ? null : book.Subtitle.Trim();
            book.Edition = string.IsNullOrWhiteSpace(book.Edition) ? null : book.Edition.Trim();
            book.Description = string.IsNullOrWhiteSpace(book.Description) ? null : book.Description.Trim();
            book.CoverImagePath = string.IsNullOrWhiteSpace(book.CoverImagePath) ? null : book.CoverImagePath.Trim();

            if (!string.IsNullOrWhiteSpace(book.ISBN))
            {
                book.ISBN = book.ISBN.Trim();
                if (book.ISBN.Length > 20)
                    throw new ArgumentException("Mã ISBN không được vượt quá 20 ký tự.");
                if (await _bookRepository.IsbnExistsAsync(book.ISBN, excludeBookId))
                    throw new ArgumentException($"Mã ISBN '{book.ISBN}' đã tồn tại ở một đầu sách khác.");
            }
            else
            {
                book.ISBN = null;
            }

            if (book.PublicationYear.HasValue && (book.PublicationYear.Value < 1000 || book.PublicationYear.Value > 9999))
                throw new ArgumentException("Năm xuất bản phải nằm trong khoảng 1000 - 9999.");

            if (book.PageCount.HasValue && book.PageCount.Value <= 0)
                throw new ArgumentException("Số trang sách phải lớn hơn 0.");
        }
    }
}
