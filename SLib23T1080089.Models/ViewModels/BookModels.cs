using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.Models.ViewModels
{
    /// <summary>
    /// Thông tin đầu sách hiển thị trên danh sách (gồm entity Book và tên NXB, ngôn ngữ, tác giả, số bản sao).
    /// </summary>
    public class BookListItem : Book
    {
        public string? PublisherName { get; set; }
        public string? LanguageName { get; set; }
        public string AuthorNames { get; set; } = string.Empty;
        public string CategoryNames { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
    }

    /// <summary>
    /// Kết quả tìm kiếm đầu sách có phân trang và giữ nguyên tiêu chí lọc.
    /// </summary>
    public class BookSearchResult
    {
        public List<BookListItem> Items { get; set; } = [];
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => PageSize > 0 ? Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize)) : 1;

        public int? CategoryId { get; set; }
        public int? PublisherId { get; set; }
        public int? LanguageId { get; set; }
        public string? SearchTerm { get; set; }
    }

    /// <summary>
    /// Lịch sử mượn trả của một bản sao sách vật lý (BookCopy).
    /// </summary>
    public class BookCopyLoanHistoryItem
    {
        public int LoanItemId { get; set; }
        public int LoanId { get; set; }
        public string LoanCode { get; set; } = string.Empty;
        public string MemberCode { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public DateTime BorrowedAt { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string ItemStatus { get; set; } = string.Empty;
        public string? ReturnCondition { get; set; }
        public string? Notes { get; set; }
    }
}
