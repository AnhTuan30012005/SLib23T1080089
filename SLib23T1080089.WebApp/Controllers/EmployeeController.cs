using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.WebApp.Controllers
{
    [Authorize(Roles = WebUserRoles.Administrator)]
    public class EmployeeController(IEmployeeService _employeeService) : Controller
    {
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                employees = employees.Where(e =>
                    e.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(e.Email) && e.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(e.Phone) && e.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();
                ViewBag.SearchTerm = keyword;
            }

            return View(employees);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã nhân viên không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Employee { IsWorking = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            try
            {
                await _employeeService.AddEmployeeAsync(employee);
                TempData["SuccessMessage"] = $"Thêm mới nhân viên '{employee.FullName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(employee);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã nhân viên không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                employee.Password = string.Empty;
                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId)
            {
                TempData["ErrorMessage"] = "Mã nhân viên không khớp.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(employee);

            try
            {
                await _employeeService.UpdateEmployeeAsync(employee);
                TempData["SuccessMessage"] = $"Cập nhật nhân viên '{employee.FullName}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(employee);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã nhân viên không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                return View(employee);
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
                await _employeeService.DeleteEmployeeAsync(id);
                TempData["SuccessMessage"] = "Xóa nhân viên thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
