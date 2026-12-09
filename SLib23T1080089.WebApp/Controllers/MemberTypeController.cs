using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    /// <summary>
    /// Controller điều hướng và xử lý các yêu cầu liên quan đến quản lý Loại độc giả (MemberType).
    /// </summary>
    [Authorize]
    public class MemberTypeController(IMemberTypeService _memberTypeService) : Controller
    {
        /// <summary>
        /// Hiển thị danh sách toàn bộ loại độc giả hoặc lọc theo từ khóa tìm kiếm.
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var memberTypes = await _memberTypeService.GetAllMemberTypesAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                memberTypes = memberTypes.Where(m =>
                    !string.IsNullOrEmpty(m.TypeName) && m.TypeName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                ViewBag.SearchTerm = keyword;
            }

            return View(memberTypes);
        }

        /// <summary>
        /// Xem thông tin chi tiết loại độc giả.
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã loại độc giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var memberType = await _memberTypeService.GetMemberTypeByIdAsync(id);
                return View(memberType);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Hiển thị form thêm mới loại độc giả.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new MemberType { IsActive = true, MaxActiveLoans = 3, LoanPeriodDays = 14, MaxRenewals = 0 };
            return View(model);
        }

        /// <summary>
        /// Tiếp nhận và lưu loại độc giả mới.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberType memberType)
        {
            if (!ModelState.IsValid)
            {
                return View(memberType);
            }

            try
            {
                await _memberTypeService.AddMemberTypeAsync(memberType);
                TempData["SuccessMessage"] = $"Thêm mới loại độc giả '{memberType.TypeName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(memberType);
            }
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa loại độc giả.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã loại độc giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var memberType = await _memberTypeService.GetMemberTypeByIdAsync(id);
                return View(memberType);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Cập nhật thông tin loại độc giả.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MemberType memberType)
        {
            if (id != memberType.MemberTypeId)
            {
                TempData["ErrorMessage"] = "Mã loại độc giả không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(memberType);
            }

            try
            {
                await _memberTypeService.UpdateMemberTypeAsync(memberType);
                TempData["SuccessMessage"] = $"Cập nhật loại độc giả '{memberType.TypeName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(memberType);
            }
        }

        /// <summary>
        /// Hiển thị form Danger xác nhận xóa loại độc giả.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã loại độc giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var memberType = await _memberTypeService.GetMemberTypeByIdAsync(id);
                return View(memberType);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Xóa loại độc giả khỏi hệ thống.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã loại độc giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _memberTypeService.DeleteMemberTypeAsync(id);
                TempData["SuccessMessage"] = "Xóa loại độc giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
