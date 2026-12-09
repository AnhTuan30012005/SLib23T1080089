using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    /// <summary>
    /// Controller điều hướng và xử lý các yêu cầu liên quan đến quản lý Ngôn ngữ sách (Language).
    /// </summary>
    [Authorize]
    public class LanguageController(ILanguageService _languageService) : Controller
    {
        /// <summary>
        /// Hiển thị danh sách toàn bộ ngôn ngữ hoặc lọc theo từ khóa tìm kiếm.
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var languages = await _languageService.GetAllLanguagesAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                languages = languages.Where(l =>
                    (!string.IsNullOrEmpty(l.LanguageCode) && l.LanguageCode.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(l.LanguageName) && l.LanguageName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                ViewBag.SearchTerm = keyword;
            }

            return View(languages);
        }

        /// <summary>
        /// Xem thông tin chi tiết một ngôn ngữ.
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã ngôn ngữ không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var language = await _languageService.GetLanguageByIdAsync(id);
                return View(language);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Hiển thị form thêm mới ngôn ngữ.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Language { IsActive = true };
            return View(model);
        }

        /// <summary>
        /// Tiếp nhận và lưu ngôn ngữ mới.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Language language)
        {
            if (!ModelState.IsValid)
            {
                return View(language);
            }

            try
            {
                await _languageService.AddLanguageAsync(language);
                TempData["SuccessMessage"] = $"Thêm mới ngôn ngữ '{language.LanguageName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(language);
            }
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa ngôn ngữ.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã ngôn ngữ không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var language = await _languageService.GetLanguageByIdAsync(id);
                return View(language);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Cập nhật thông tin ngôn ngữ.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Language language)
        {
            if (id != language.LanguageId)
            {
                TempData["ErrorMessage"] = "Mã ngôn ngữ không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(language);
            }

            try
            {
                await _languageService.UpdateLanguageAsync(language);
                TempData["SuccessMessage"] = $"Cập nhật ngôn ngữ '{language.LanguageName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(language);
            }
        }

        /// <summary>
        /// Hiển thị form Danger xác nhận xóa ngôn ngữ.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã ngôn ngữ không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var language = await _languageService.GetLanguageByIdAsync(id);
                return View(language);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Xóa ngôn ngữ khỏi hệ thống.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã ngôn ngữ không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _languageService.DeleteLanguageAsync(id);
                TempData["SuccessMessage"] = "Xóa ngôn ngữ thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
