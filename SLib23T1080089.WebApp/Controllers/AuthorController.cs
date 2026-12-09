using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    /// <summary>
    /// Controller điều hướng và xử lý các yêu cầu liên quan đến quản lý Tác giả (Author).
    /// </summary>
    [Authorize]
    public class AuthorController(IAuthorService _authorService) : Controller
    {
        /// <summary>
        /// Hiển thị danh sách toàn bộ tác giả hoặc lọc theo từ khóa tìm kiếm.
        /// </summary>
        /// <param name="searchTerm">Từ khóa tìm kiếm (tên hoặc tiểu sử)</param>
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var authors = await _authorService.GetAllAuthorsAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                authors = authors.Where(a =>
                    (!string.IsNullOrEmpty(a.AuthorName) && a.AuthorName.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(a.Biography) && a.Biography.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                ViewBag.SearchTerm = keyword;
            }

            return View(authors);
        }

        /// <summary>
        /// Xem chi tiết thông tin của một tác giả.
        /// </summary>
        /// <param name="id">Mã tác giả</param>
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã tác giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var author = await _authorService.GetAuthorByIdAsync(id);
                return View(author);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Hiển thị form thêm mới tác giả.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Author
            {
                IsActive = true
            };
            return View(model);
        }

        /// <summary>
        /// Tiếp nhận và xử lý dữ liệu thêm mới tác giả.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author author)
        {
            if (!ModelState.IsValid)
            {
                return View(author);
            }

            try
            {
                await _authorService.AddAuthorAsync(author);
                TempData["SuccessMessage"] = $"Thêm mới tác giả '{author.AuthorName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(author);
            }
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa thông tin tác giả.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã tác giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var author = await _authorService.GetAuthorByIdAsync(id);
                return View(author);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Tiếp nhận và xử lý cập nhật thông tin tác giả.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Author author)
        {
            if (id != author.AuthorId)
            {
                TempData["ErrorMessage"] = "Mã tác giả không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(author);
            }

            try
            {
                await _authorService.UpdateAuthorAsync(author);
                TempData["SuccessMessage"] = $"Cập nhật tác giả '{author.AuthorName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(author);
            }
        }

        /// <summary>
        /// Hiển thị form Danger xác nhận xóa tác giả.
        /// </summary>
        /// <param name="id">Mã tác giả cần xóa</param>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã tác giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var author = await _authorService.GetAuthorByIdAsync(id);
                return View(author);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Tiếp nhận yêu cầu và thực hiện xóa tác giả khỏi hệ thống.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã tác giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _authorService.DeleteAuthorAsync(id);
                TempData["SuccessMessage"] = "Xóa tác giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
