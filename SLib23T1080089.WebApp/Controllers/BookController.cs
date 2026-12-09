using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    [Authorize]
    public class BookController(
        IBookService _bookService,
        IPublisherService _publisherService,
        ILanguageService _languageService,
        IAuthorService _authorService,
        ICategoryService _categoryService,
        ILocationService _locationService,
        IWebHostEnvironment _webHostEnvironment,
        IConfiguration _configuration) : Controller
    {
        public async Task<IActionResult> Index(
            int? categoryId = null,
            int? publisherId = null,
            int? languageId = null,
            string? searchTerm = null,
            int page = 1)
        {
            const int pageSize = 10;
            var result = await _bookService.SearchBooksAsync(categoryId, publisherId, languageId, searchTerm, page, pageSize);

            ViewBag.Categories = (await _categoryService.GetAllCategoriesAsync()).Where(c => c.IsActive).ToList();
            ViewBag.Publishers = (await _publisherService.GetAllPublishersAsync()).Where(p => p.IsActive).ToList();
            ViewBag.Languages = (await _languageService.GetAllLanguagesAsync()).Where(l => l.IsActive).ToList();

            return View(result);
        }

        public async Task<IActionResult> Details(
            int id,
            string? copySearch = null,
            int? copyLocationId = null,
            string? copyStatus = null,
            string? copyCondition = null)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã đầu sách không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                await LoadLookupsAsync();
                ViewBag.SelectedAuthorIds = await _bookService.GetAuthorIdsByBookAsync(id);
                ViewBag.SelectedCategoryIds = await _bookService.GetCategoryIdsByBookAsync(id);

                var allCopies = await _bookService.GetCopiesByBookIdAsync(id);
                ViewBag.TotalCopiesCount = allCopies.Count;
                ViewBag.AvailableCopiesCount = allCopies.Count(c => c.CopyStatus == "Available");
                ViewBag.OnLoanCopiesCount = allCopies.Count(c => c.CopyStatus == "OnLoan");
                ViewBag.OtherCopiesCount = allCopies.Count(c => c.CopyStatus != "Available" && c.CopyStatus != "OnLoan");
                ViewBag.InUseCopyIds = await _bookService.GetInUseCopyIdsAsync(allCopies.Select(c => c.BookCopyId));

                IEnumerable<BookCopy> filtered = allCopies;
                if (!string.IsNullOrWhiteSpace(copySearch))
                {
                    var kw = copySearch.Trim();
                    filtered = filtered.Where(c =>
                        c.Barcode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrWhiteSpace(c.Notes) && c.Notes.Contains(kw, StringComparison.OrdinalIgnoreCase)));
                }
                if (copyLocationId.HasValue && copyLocationId.Value > 0)
                    filtered = filtered.Where(c => c.LocationId == copyLocationId.Value);
                if (!string.IsNullOrWhiteSpace(copyStatus))
                    filtered = filtered.Where(c => string.Equals(c.CopyStatus, copyStatus.Trim(), StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrWhiteSpace(copyCondition))
                    filtered = filtered.Where(c => string.Equals(c.CopyCondition, copyCondition.Trim(), StringComparison.OrdinalIgnoreCase));

                ViewBag.BookCopies = filtered.ToList();
                ViewBag.CopySearch = copySearch;
                ViewBag.CopyLocationId = copyLocationId;
                ViewBag.CopyStatus = copyStatus;
                ViewBag.CopyCondition = copyCondition;

                var allLocations = await _locationService.GetAllLocationsAsync();
                ViewBag.Locations = allLocations.Where(l => l.IsActive).ToList();
                ViewBag.LocationNames = allLocations.ToDictionary(l => l.LocationId, l => $"{l.LocationCode} - {l.LocationName}");
                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View(new Book { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book, string submitAction = "saveAndEdit")
        {
            book.IsActive = true;

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(book);
            }

            try
            {
                var newId = await _bookService.AddBookAsync(book);
                if (string.Equals(submitAction, "saveAndNew", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["SuccessMessage"] = $"Đã lưu đầu sách '{book.Title}' (#{newId})! Tiếp tục nhập đầu sách mới.";
                    return RedirectToAction(nameof(Create));
                }

                TempData["SuccessMessage"] = $"Đã lưu đầu sách '{book.Title}'! Tiếp tục cập nhật các thông tin chi tiết, tác giả và phân loại.";
                return RedirectToAction(nameof(Edit), new { id = newId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadLookupsAsync();
                return View(book);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã đầu sách không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                await LoadLookupsAsync();
                ViewBag.SelectedAuthorIds = await _bookService.GetAuthorIdsByBookAsync(id);
                ViewBag.SelectedCategoryIds = await _bookService.GetCategoryIdsByBookAsync(id);
                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Book book,
            int[]? authorIds,
            int[]? categoryIds,
            IFormFile? coverImage = null,
            bool removeCover = false)
        {
            if (id != book.BookId)
            {
                TempData["ErrorMessage"] = "Mã đầu sách không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (coverImage != null && coverImage.Length > 0)
            {
                var ext = Path.GetExtension(coverImage.FileName).ToLowerInvariant();
                string[] allowedExts = [".jpg", ".jpeg", ".png", ".webp"];
                if (!allowedExts.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Ảnh bìa chỉ hỗ trợ định dạng .jpg, .jpeg, .png hoặc .webp.");
                }
                else if (coverImage.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(string.Empty, "Dung lượng ảnh bìa không được vượt quá 5 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                ViewBag.SelectedAuthorIds = authorIds?.ToList() ?? [];
                ViewBag.SelectedCategoryIds = categoryIds?.ToList() ?? [];
                return View(book);
            }

            try
            {
                var existingBook = await _bookService.GetBookByIdAsync(id);
                book.CoverImagePath = existingBook.CoverImagePath;

                if (removeCover)
                {
                    DeleteLocalCoverFile(existingBook.CoverImagePath);
                    book.CoverImagePath = null;
                }
                else if (coverImage != null && coverImage.Length > 0)
                {
                    var ext = Path.GetExtension(coverImage.FileName).ToLowerInvariant();
                    var uploadRoot = UploadStorageHelper.ResolveUploadRoot(_configuration, _webHostEnvironment.ContentRootPath);
                    var coverFolder = Path.Combine(uploadRoot, "covers");
                    Directory.CreateDirectory(coverFolder);

                    var fileName = $"book-{id}-{Guid.NewGuid():N}{ext}";
                    var fullPath = Path.Combine(coverFolder, fileName);
                    await using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await coverImage.CopyToAsync(stream);
                    }

                    DeleteLocalCoverFile(existingBook.CoverImagePath);
                    book.CoverImagePath = $"{UploadStorageHelper.RequestPathPrefix}/covers/{fileName}";
                }

                await _bookService.UpdateBookAsync(book, authorIds, categoryIds);
                TempData["SuccessMessage"] = $"Cập nhật đầu sách '{book.Title}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadLookupsAsync();
                ViewBag.SelectedAuthorIds = authorIds?.ToList() ?? [];
                ViewBag.SelectedCategoryIds = categoryIds?.ToList() ?? [];
                return View(book);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickAddAuthor([FromForm] string authorName)
        {
            if (string.IsNullOrWhiteSpace(authorName))
                return BadRequest(new { success = false, message = "Vui lòng nhập tên tác giả." });

            var trimmedName = authorName.Trim();
            try
            {
                var existing = (await _authorService.GetAllAuthorsAsync())
                    .FirstOrDefault(a => a.AuthorName.Equals(trimmedName, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    if (!existing.IsActive)
                    {
                        await _authorService.ChangeStatusAsync(existing.AuthorId, true);
                    }
                    return Json(new { success = true, authorId = existing.AuthorId, authorName = existing.AuthorName, existed = true });
                }

                var newAuthor = new Author
                {
                    AuthorName = trimmedName,
                    IsActive = true
                };
                var newId = await _authorService.AddAuthorAsync(newAuthor);
                return Json(new { success = true, authorId = newId, authorName = newAuthor.AuthorName, existed = false });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã đầu sách không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                await LoadLookupsAsync();
                ViewBag.CopyCount = (await _bookService.GetCopiesByBookIdAsync(id)).Count;
                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _bookService.DeleteBookAsync(id);
                TempData["SuccessMessage"] = "Đã xóa mềm đầu sách (chuyển trạng thái Ngừng hoạt động)!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCopy(BookCopy copy)
        {
            try
            {
                await _bookService.AddCopyAsync(copy);
                TempData["SuccessMessage"] = $"Đã tạo bản sao mã vạch tự sinh '{copy.Barcode}' vào kho!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = copy.BookId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCopies(
            int bookId,
            int quantity = 1,
            int? locationId = null,
            DateTime? acquisitionDate = null,
            decimal? acquisitionPrice = null,
            string copyCondition = "Good",
            string? notes = null)
        {
            try
            {
                var created = await _bookService.AddCopiesBatchAsync(
                    bookId,
                    quantity,
                    locationId,
                    acquisitionDate,
                    acquisitionPrice,
                    copyCondition,
                    notes);

                var barcodePreview = created.Count <= 5
                    ? string.Join(", ", created.Select(c => c.Barcode))
                    : $"{created[0].Barcode} ... {created[^1].Barcode}";

                TempData["SuccessMessage"] = $"Đã nhập kho {created.Count} bản sao với mã vạch tự sinh không trùng: {barcodePreview}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = bookId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCopy(BookCopy copy)
        {
            try
            {
                await _bookService.UpdateCopyAsync(copy);
                TempData["SuccessMessage"] = "Đã cập nhật thông tin bản sao sách thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = copy.BookId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkCopyAction(
            int bookId,
            int[]? copyIds,
            string bulkAction,
            int? bulkLocationId = null,
            string? bulkStatus = null,
            string? bulkCondition = null)
        {
            if (copyIds == null || copyIds.Length == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn ít nhất một bản sao để thực hiện thao tác hàng loạt.";
                return RedirectToAction(nameof(Details), new { id = bookId });
            }

            try
            {
                switch (bulkAction)
                {
                    case "moveLocation":
                        var moved = await _bookService.BulkUpdateCopiesLocationAsync(bookId, copyIds, bulkLocationId);
                        TempData["SuccessMessage"] = $"Đã chuyển vị trí kệ cho {moved} bản sao.";
                        break;

                    case "changeStatus":
                        if (string.IsNullOrWhiteSpace(bulkStatus))
                            throw new ArgumentException("Vui lòng chọn trạng thái cần cập nhật.");
                        var (updatedStatus, skippedOnLoan) = await _bookService.BulkUpdateCopiesStatusAsync(bookId, copyIds, bulkStatus);
                        TempData["SuccessMessage"] = skippedOnLoan > 0
                            ? $"Đã cập nhật trạng thái cho {updatedStatus} bản sao (tự động bỏ qua {skippedOnLoan} bản sao đang được mượn)."
                            : $"Đã cập nhật trạng thái sang '{bulkStatus}' cho {updatedStatus} bản sao.";
                        break;

                    case "changeCondition":
                        if (string.IsNullOrWhiteSpace(bulkCondition))
                            throw new ArgumentException("Vui lòng chọn tình trạng vật lý cần cập nhật.");
                        var updatedCondition = await _bookService.BulkUpdateCopiesConditionAsync(bookId, copyIds, bulkCondition);
                        TempData["SuccessMessage"] = $"Đã cập nhật tình trạng vật lý sang '{bulkCondition}' cho {updatedCondition} bản sao.";
                        break;

                    case "delete":
                        var (deleted, skippedInUse) = await _bookService.BulkDeleteCopiesAsync(bookId, copyIds);
                        if (deleted == 0 && skippedInUse > 0)
                            TempData["ErrorMessage"] = $"Không xóa được {skippedInUse} bản sao đã chọn vì đang được mượn hoặc đã có lịch sử mượn trả.";
                        else if (skippedInUse > 0)
                            TempData["SuccessMessage"] = $"Đã xóa {deleted} bản sao chưa dùng; giữ lại {skippedInUse} bản sao đang mượn hoặc đã có lịch sử mượn trả.";
                        else
                            TempData["SuccessMessage"] = $"Đã xóa {deleted} bản sao khỏi kho.";
                        break;

                    default:
                        TempData["ErrorMessage"] = "Thao tác hàng loạt không hợp lệ.";
                        break;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = bookId });
        }

        [HttpGet]
        public async Task<IActionResult> CopyHistory(int bookCopyId)
        {
            try
            {
                var copy = await _bookService.GetCopyByIdAsync(bookCopyId);
                var history = await _bookService.GetCopyLoanHistoryAsync(bookCopyId);
                return Json(new
                {
                    success = true,
                    barcode = copy.Barcode,
                    copyStatus = copy.CopyStatus,
                    copyCondition = copy.CopyCondition,
                    history = history.Select(h => new
                    {
                        h.LoanId,
                        h.LoanCode,
                        h.MemberCode,
                        h.MemberName,
                        borrowedAt = h.BorrowedAt.ToString("dd/MM/yyyy HH:mm"),
                        dueAt = h.DueAt.ToString("dd/MM/yyyy"),
                        returnedAt = h.ReturnedAt?.ToString("dd/MM/yyyy HH:mm"),
                        h.ItemStatus,
                        h.ReturnCondition,
                        h.Notes
                    })
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCopy(int bookCopyId, int bookId)
        {
            try
            {
                await _bookService.DeleteCopyAsync(bookCopyId);
                TempData["SuccessMessage"] = "Đã xóa bản sao sách khỏi kho.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = bookId });
        }

        private async Task LoadLookupsAsync()
        {
            var publishers = await _publisherService.GetAllPublishersAsync();
            var languages = await _languageService.GetAllLanguagesAsync();
            var authors = await _authorService.GetAllAuthorsAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();

            ViewBag.Publishers = publishers.Where(p => p.IsActive).ToList();
            ViewBag.Languages = languages.Where(l => l.IsActive).ToList();
            ViewBag.Authors = authors.Where(a => a.IsActive).ToList();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

            ViewBag.PublisherNames = publishers.ToDictionary(p => p.PublisherId, p => p.PublisherName);
            ViewBag.LanguageNames = languages.ToDictionary(l => l.LanguageId, l => l.LanguageName);
            ViewBag.AuthorNames = authors.ToDictionary(a => a.AuthorId, a => a.AuthorName);
            ViewBag.CategoryNames = categories.ToDictionary(c => c.CategoryId, c => c.CategoryName);
        }

        private void DeleteLocalCoverFile(string? coverImagePath)
        {
            if (string.IsNullOrWhiteSpace(coverImagePath) ||
                !coverImagePath.StartsWith("/uploads/covers/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var relativeUnderUploads = coverImagePath["/uploads/".Length..].Replace('/', Path.DirectorySeparatorChar);
            var externalPath = Path.Combine(
                UploadStorageHelper.ResolveUploadRoot(_configuration, _webHostEnvironment.ContentRootPath),
                relativeUnderUploads);
            if (System.IO.File.Exists(externalPath))
            {
                System.IO.File.Delete(externalPath);
            }

            var legacyWebRootPath = Path.Combine(
                _webHostEnvironment.WebRootPath,
                coverImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(legacyWebRootPath))
            {
                System.IO.File.Delete(legacyWebRootPath);
            }
        }
    }
}
