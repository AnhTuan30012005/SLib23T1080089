using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    /// <summary>
    /// Controller điều hướng và xử lý các yêu cầu liên quan đến quản lý Vị trí kệ sách (Location).
    /// </summary>
    [Authorize]
    public class LocationController(ILocationService _locationService) : Controller
    {
        /// <summary>
        /// Hiển thị danh sách toàn bộ vị trí lưu trữ sách hoặc lọc theo từ khóa tìm kiếm.
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var locations = await _locationService.GetAllLocationsAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                locations = locations.Where(l =>
                    (!string.IsNullOrEmpty(l.LocationCode) && l.LocationCode.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(l.LocationName) && l.LocationName.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(l.Floor) && l.Floor.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(l.Room) && l.Room.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(l.Shelf) && l.Shelf.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                ViewBag.SearchTerm = keyword;
            }

            return View(locations);
        }

        /// <summary>
        /// Xem thông tin chi tiết vị trí.
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã vị trí không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var location = await _locationService.GetLocationByIdAsync(id);
                return View(location);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Hiển thị form thêm mới vị trí lưu trữ.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Location { IsActive = true };
            return View(model);
        }

        /// <summary>
        /// Tiếp nhận và lưu vị trí mới.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Location location)
        {
            if (!ModelState.IsValid)
            {
                return View(location);
            }

            try
            {
                await _locationService.AddLocationAsync(location);
                TempData["SuccessMessage"] = $"Thêm mới vị trí '{location.LocationName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(location);
            }
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa vị trí lưu trữ.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã vị trí không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var location = await _locationService.GetLocationByIdAsync(id);
                return View(location);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Cập nhật thông tin vị trí lưu trữ.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Location location)
        {
            if (id != location.LocationId)
            {
                TempData["ErrorMessage"] = "Mã vị trí không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(location);
            }

            try
            {
                await _locationService.UpdateLocationAsync(location);
                TempData["SuccessMessage"] = $"Cập nhật vị trí '{location.LocationName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(location);
            }
        }

        /// <summary>
        /// Hiển thị form Danger xác nhận xóa vị trí lưu trữ.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã vị trí không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var location = await _locationService.GetLocationByIdAsync(id);
                return View(location);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Xóa vị trí lưu trữ khỏi hệ thống.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã vị trí không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _locationService.DeleteLocationAsync(id);
                TempData["SuccessMessage"] = "Xóa vị trí thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
