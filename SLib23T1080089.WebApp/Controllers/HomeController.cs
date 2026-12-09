using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080089.BusinessLayer;
using SLib23T1080089.WebApp.Models;

namespace SLib23T1080089.WebApp.Controllers
{
    [Authorize]
    public class HomeController(
        IBookService _bookService,
        IMemberService _memberService,
        IEmployeeService _employeeService,
        ILoanService _loanService,
        IAuthorService _authorService,
        IPublisherService _publisherService,
        ICategoryService _categoryService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                var copies = await _bookService.GetAllCopiesAsync();
                var members = await _memberService.GetAllMembersAsync();
                var employees = await _employeeService.GetAllEmployeesAsync();
                var loans = await _loanService.GetAllLoansAsync();
                var activeBorrowed = await _loanService.GetActiveBorrowedItemsAsync();
                var authors = await _authorService.GetAllAuthorsAsync();
                var publishers = await _publisherService.GetAllPublishersAsync();
                var categories = await _categoryService.GetAllCategoriesAsync();

                ViewBag.TotalBooks = books.Count;
                ViewBag.TotalCopies = copies.Count;
                ViewBag.AvailableCopies = copies.Count(c => c.CopyStatus == "Available");
                ViewBag.TotalMembers = members.Count;
                ViewBag.ActiveMembers = members.Count(m => m.MemberStatus == "Active");
                ViewBag.TotalEmployees = employees.Count(e => e.IsWorking);
                ViewBag.ActiveLoans = loans.Count(l => l.LoanStatus == "Active");
                ViewBag.BorrowedItemsCount = activeBorrowed.Count;
                ViewBag.OverdueItemsCount = activeBorrowed.Count(i => i.DueAt < DateTime.Now);
                ViewBag.TotalAuthors = authors.Count;
                ViewBag.TotalPublishers = publishers.Count;
                ViewBag.TotalCategories = categories.Count;
            }
            catch (Exception ex)
            {
                ViewBag.DashboardError = $"Chưa kết nối được cơ sở dữ liệu thống kê: {ex.Message}";
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
