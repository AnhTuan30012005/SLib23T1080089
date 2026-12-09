using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;

namespace SLib23T1080089.WebApp.Controllers
{
    [Authorize]
    public class LoanController(
        ILoanService _loanService,
        IMemberService _memberService,
        IEmployeeService _employeeService,
        IBookService _bookService) : Controller
    {
        public async Task<IActionResult> Index(string? searchTerm = null, string? status = null)
        {
            var loans = await _loanService.GetAllLoansAsync();
            var members = await _memberService.GetAllMembersAsync();
            var employees = await _employeeService.GetAllEmployeesAsync();

            var memberMap = members.ToDictionary(m => m.MemberId, m => $"{m.MemberCode} - {m.FullName}");
            var employeeMap = employees.ToDictionary(e => e.EmployeeId, e => e.FullName);

            ViewBag.MemberNames = memberMap;
            ViewBag.EmployeeNames = employeeMap;
            ViewBag.SelectedStatus = status;

            if (!string.IsNullOrWhiteSpace(status))
            {
                loans = loans.Where(l => string.Equals(l.LoanStatus, status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                loans = loans.Where(l =>
                    l.LoanCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (memberMap.TryGetValue(l.MemberId, out var mName) && mName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();
                ViewBag.SearchTerm = keyword;
            }

            return View(loans);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Mã phiếu mượn không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var loan = await _loanService.GetLoanByIdAsync(id);
                var items = await _loanService.GetLoanItemsAsync(id);
                await LoadLoanLookupsAsync();
                ViewBag.LoanItems = items;
                return View(loan);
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
            await LoadCreateLookupsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int memberId, int? employeeId, int[]? bookCopyIds, DateTime? dueDate, string? notes)
        {
            try
            {
                var loanId = await _loanService.CreateLoanAsync(memberId, employeeId, bookCopyIds ?? [], dueDate, notes);
                TempData["SuccessMessage"] = "Lập phiếu mượn sách thành công!";
                return RedirectToAction(nameof(Details), new { id = loanId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ViewBag.SelectedMemberId = memberId;
                ViewBag.SelectedEmployeeId = employeeId;
                ViewBag.SelectedBookCopyIds = bookCopyIds?.ToList() ?? [];
                ViewBag.SelectedDueDate = dueDate?.ToString("yyyy-MM-dd") ?? "";
                ViewBag.Notes = notes;
                await LoadCreateLookupsAsync();
                return View();
            }
        }

        public async Task<IActionResult> Returns(string? searchTerm = null)
        {
            var activeItems = await _loanService.GetActiveBorrowedItemsAsync();
            var loans = await _loanService.GetAllLoansAsync();
            await LoadLoanLookupsAsync();

            var loanMap = loans.ToDictionary(l => l.LoanId, l => l);
            ViewBag.LoanMap = loanMap;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var keyword = searchTerm.Trim();
                var copyLabels = ViewBag.CopyLabels as Dictionary<int, string> ?? [];
                var memberNames = ViewBag.MemberNames as Dictionary<int, string> ?? [];

                activeItems = activeItems.Where(i =>
                    (loanMap.TryGetValue(i.LoanId, out var loan) &&
                        (loan.LoanCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                         (memberNames.TryGetValue(loan.MemberId, out var mName) && mName.Contains(keyword, StringComparison.OrdinalIgnoreCase)))) ||
                    (copyLabels.TryGetValue(i.BookCopyId, out var cLabel) && cLabel.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                ViewBag.SearchTerm = keyword;
            }

            return View(activeItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnItem(int loanItemId, int? loanId, string itemStatus, string? returnCondition, string? notes, string? returnTo)
        {
            try
            {
                await _loanService.ReturnItemAsync(loanItemId, itemStatus, returnCondition, notes);
                TempData["SuccessMessage"] = itemStatus == "Lost"
                    ? "Đã ghi nhận báo mất bản sao sách và cập nhật kho."
                    : "Đã xác nhận trả sách thành công và đưa sách về trạng thái sẵn sàng!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            if (string.Equals(returnTo, "Returns", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction(nameof(Returns));

            return loanId.HasValue && loanId.Value > 0
                ? RedirectToAction(nameof(Details), new { id = loanId.Value })
                : RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _loanService.CancelLoanAsync(id);
                TempData["SuccessMessage"] = "Đã hủy phiếu mượn và hoàn trả trạng thái bản sao về kho.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCreateLookupsAsync()
        {
            var members = (await _memberService.GetAllMembersAsync()).Where(m => m.MemberStatus == "Active").ToList();
            var employees = (await _employeeService.GetAllEmployeesAsync()).Where(e => e.IsWorking).ToList();
            var availableCopies = await _bookService.GetAvailableCopiesAsync();
            var books = (await _bookService.GetAllBooksAsync()).ToDictionary(b => b.BookId, b => b.Title);

            ViewBag.Members = members;
            ViewBag.Employees = employees;
            ViewBag.AvailableCopies = availableCopies;
            ViewBag.BookTitles = books;
        }

        private async Task LoadLoanLookupsAsync()
        {
            var members = await _memberService.GetAllMembersAsync();
            var employees = await _employeeService.GetAllEmployeesAsync();
            var copies = await _bookService.GetAllCopiesAsync();
            var books = (await _bookService.GetAllBooksAsync()).ToDictionary(b => b.BookId, b => b.Title);

            ViewBag.MemberNames = members.ToDictionary(m => m.MemberId, m => $"{m.MemberCode} - {m.FullName}");
            ViewBag.EmployeeNames = employees.ToDictionary(e => e.EmployeeId, e => e.FullName);
            ViewBag.CopyLabels = copies.ToDictionary(
                c => c.BookCopyId,
                c => $"{c.Barcode} — {(books.TryGetValue(c.BookId, out var t) ? t : $"Book #{c.BookId}")}");
        }
    }
}
