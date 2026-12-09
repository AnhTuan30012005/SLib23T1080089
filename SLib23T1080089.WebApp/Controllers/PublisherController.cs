using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    /// <summary>
    /// Controller điều hướng và xử lý các yêu cầu liên quan đến quản lý Nhà xuất bản (Publisher).
    /// </summary>
    [Authorize]
    public class PublisherController(IPublisherService _publisherService) : Controller
    {
        /// <summary>
        /// Hiển thị danh sách toàn bộ nhà xuất bản hoặc lọc theo từ khóa tìm kiếm.
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var publishers = await _publisherService.GetAllPublishersAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                publishers = publishers.Where(p =>
                    (!string.IsNullOrEmpty(p.PublisherName) && p.PublisherName.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Address) && p.Address.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Phone) && p.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Email) && p.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                ViewBag.SearchTerm = keyword;
            }

            return View(publishers);
        }

        /// <summary>
        /// Xem thông tin chi tiết nhà xuất bản.
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã nhà xuất bản không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return View(publisher);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Hiển thị form thêm mới nhà xuất bản.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Publisher { IsActive = true };
            return View(model);
        }

        /// <summary>
        /// Tiếp nhận và lưu nhà xuất bản mới.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Publisher publisher)
        {
            if (!ModelState.IsValid)
            {
                return View(publisher);
            }

            try
            {
                await _publisherService.AddPublisherAsync(publisher);
                TempData["SuccessMessage"] = $"Thêm mới nhà xuất bản '{publisher.PublisherName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(publisher);
            }
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa nhà xuất bản.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã nhà xuất bản không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return View(publisher);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Cập nhật thông tin nhà xuất bản.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Publisher publisher)
        {
            if (id != publisher.PublisherId)
            {
                TempData["ErrorMessage"] = "Mã nhà xuất bản không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(publisher);
            }

            try
            {
                await _publisherService.UpdatePublisherAsync(publisher);
                TempData["SuccessMessage"] = $"Cập nhật nhà xuất bản '{publisher.PublisherName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(publisher);
            }
        }

        /// <summary>
        /// Hiển thị form Danger xác nhận xóa nhà xuất bản.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã nhà xuất bản không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return View(publisher);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Xóa nhà xuất bản khỏi hệ thống.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã nhà xuất bản không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _publisherService.DeletePublisherAsync(id);
                TempData["SuccessMessage"] = "Xóa nhà xuất bản thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
