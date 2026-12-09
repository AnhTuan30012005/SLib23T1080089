using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    /// <summary>
    /// Controller điều hướng và xử lý các yêu cầu liên quan đến quản lý Thể loại sách (Category).
    /// </summary>
    [Authorize]
    public class CategoryController(ICategoryService _categoryService) : Controller
    {
        /// <summary>
        /// Hiển thị danh sách toàn bộ thể loại sách hoặc lọc theo từ khóa tìm kiếm.
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var allCategories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.CategoryNames = allCategories.ToDictionary(c => c.CategoryId, c => c.CategoryName);

            var categories = allCategories;
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                categories = allCategories.Where(c =>
                    (!string.IsNullOrEmpty(c.CategoryName) && c.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                ViewBag.SearchTerm = keyword;
            }

            return View(categories);
        }

        /// <summary>
        /// Xem thông tin chi tiết một thể loại.
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã thể loại không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);
                if (category.ParentCategoryId.HasValue)
                {
                    var all = await _categoryService.GetAllCategoriesAsync();
                    ViewBag.ParentCategoryName = all.FirstOrDefault(c => c.CategoryId == category.ParentCategoryId.Value)?.CategoryName;
                }
                return View(category);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Hiển thị form thêm mới thể loại.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.ParentCategories = categories.Where(c => c.IsActive).ToList();
            var model = new Category { IsActive = true };
            return View(model);
        }

        /// <summary>
        /// Tiếp nhận và lưu thể loại mới.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.ParentCategories = categories.Where(c => c.IsActive).ToList();
                return View(category);
            }

            try
            {
                await _categoryService.AddCategoryAsync(category);
                TempData["SuccessMessage"] = $"Thêm mới thể loại '{category.CategoryName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.ParentCategories = categories.Where(c => c.IsActive).ToList();
                return View(category);
            }
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa thể loại.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã thể loại không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.ParentCategories = categories.Where(c => c.IsActive && c.CategoryId != id).ToList();
                return View(category);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Cập nhật thông tin thể loại.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.CategoryId)
            {
                TempData["ErrorMessage"] = "Mã thể loại không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.ParentCategories = categories.Where(c => c.IsActive && c.CategoryId != id).ToList();
                return View(category);
            }

            try
            {
                await _categoryService.UpdateCategoryAsync(category);
                TempData["SuccessMessage"] = $"Cập nhật thể loại '{category.CategoryName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.ParentCategories = categories.Where(c => c.IsActive && c.CategoryId != id).ToList();
                return View(category);
            }
        }

        /// <summary>
        /// Hiển thị form Danger xác nhận xóa thể loại.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã thể loại không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);
                if (category.ParentCategoryId.HasValue)
                {
                    var all = await _categoryService.GetAllCategoriesAsync();
                    ViewBag.ParentCategoryName = all.FirstOrDefault(c => c.CategoryId == category.ParentCategoryId.Value)?.CategoryName;
                }
                return View(category);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Xóa thể loại khỏi hệ thống.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã thể loại không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _categoryService.DeleteCategoryAsync(id);
                TempData["SuccessMessage"] = "Xóa thể loại thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
