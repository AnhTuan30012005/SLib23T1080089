using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    [Authorize]
    public class MemberController(IMemberService _memberService, IMemberTypeService _memberTypeService) : Controller
    {
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var members = await _memberService.GetAllMembersAsync();
            var types = await _memberTypeService.GetAllMemberTypesAsync();
            ViewBag.MemberTypeNames = types.ToDictionary(t => t.MemberTypeId, t => t.TypeName);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                members = members.Where(m =>
                    (!string.IsNullOrEmpty(m.MemberCode) && m.MemberCode.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(m.FullName) && m.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(m.Phone) && m.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(m.Email) && m.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();
                ViewBag.SearchTerm = keyword;
            }

            return View(members);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã độc giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var member = await _memberService.GetMemberByIdAsync(id);
                var types = await _memberTypeService.GetAllMemberTypesAsync();
                ViewBag.MemberTypeName = types.FirstOrDefault(t => t.MemberTypeId == member.MemberTypeId)?.TypeName ?? $"#{member.MemberTypeId}";
                return View(member);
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
            ViewBag.MemberTypes = (await _memberTypeService.GetAllMemberTypesAsync()).Where(t => t.IsActive).ToList();
            return View(new Member
            {
                MemberCode = $"MB-{DateTime.Now:yyyy}-{Random.Shared.Next(1000, 9999)}",
                MemberStatus = "Active",
                ExpiredAt = DateTime.Today.AddYears(1)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member member)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.MemberTypes = (await _memberTypeService.GetAllMemberTypesAsync()).Where(t => t.IsActive).ToList();
                return View(member);
            }

            try
            {
                await _memberService.AddMemberAsync(member);
                TempData["SuccessMessage"] = $"Thêm mới độc giả '{member.FullName}' ({member.MemberCode}) thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.MemberTypes = (await _memberTypeService.GetAllMemberTypesAsync()).Where(t => t.IsActive).ToList();
                return View(member);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã độc giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var member = await _memberService.GetMemberByIdAsync(id);
                ViewBag.MemberTypes = (await _memberTypeService.GetAllMemberTypesAsync()).Where(t => t.IsActive).ToList();
                return View(member);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Member member)
        {
            if (id != member.MemberId)
            {
                TempData["ErrorMessage"] = "Mã độc giả không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.MemberTypes = (await _memberTypeService.GetAllMemberTypesAsync()).Where(t => t.IsActive).ToList();
                return View(member);
            }

            try
            {
                await _memberService.UpdateMemberAsync(member);
                TempData["SuccessMessage"] = $"Cập nhật độc giả '{member.FullName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.MemberTypes = (await _memberTypeService.GetAllMemberTypesAsync()).Where(t => t.IsActive).ToList();
                return View(member);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã độc giả không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var member = await _memberService.GetMemberByIdAsync(id);
                var types = await _memberTypeService.GetAllMemberTypesAsync();
                ViewBag.MemberTypeName = types.FirstOrDefault(t => t.MemberTypeId == member.MemberTypeId)?.TypeName ?? $"#{member.MemberTypeId}";
                return View(member);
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
                await _memberService.DeleteMemberAsync(id);
                TempData["SuccessMessage"] = "Xóa độc giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
