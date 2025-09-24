using LibraryManagementApi.Data;
using LibraryManagementApi.Domain;
using LibraryManagementApi.Dtos;
using LibraryManagementApi.Services.Interfaces;
using LibraryManagementApi.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApi.Services
{
    public class LoanService : ILoanService
    {
        private readonly LibraryContext _ctx;
        private readonly IConfiguration _cfg;

        public LoanService(LibraryContext ctx, IConfiguration cfg) { _ctx = ctx; _cfg = cfg; }

        public async Task<PagedResult<LoanListItemDto>> GetAsync(int? memberId, int? bookId, LoanStatus? status, int page, int pageSize)
        {
            var query = _ctx.Loans.Include(l => l.Book).Include(l => l.Member).AsQueryable();
            if (memberId.HasValue) query = query.Where(l => l.MemberId == memberId);
            if (bookId.HasValue) query = query.Where(l => l.BookId == bookId);
            if (status.HasValue) query = query.Where(l => l.Status == status);

            foreach (var loan in query.Where(l => l.Status == LoanStatus.Active && l.DueOn < DateTime.UtcNow))
                loan.Status = LoanStatus.Overdue;
            await _ctx.SaveChangesAsync();

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(l => l.IssuedOn)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(l => new LoanListItemDto(l.Id, l.BookId, l.Book.Title, l.MemberId, l.Member.FirstName + " " + l.Member.LastName, l.IssuedOn, l.DueOn, l.Status))
                .ToListAsync();

            return new PagedResult<LoanListItemDto> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
        }

        public async Task<int> IssueAsync(IssueRequestDto req)
        {
            var maxLoans = _cfg.GetValue<int>("LoanPolicy:MaxActiveLoansPerMember", 5);
            var defaultDays = _cfg.GetValue<int>("LoanPolicy:DefaultLoanDays", 14);

            var member = await _ctx.Members.Include(m => m.Loans).FirstOrDefaultAsync(m => m.Id == req.MemberId)
                ?? throw new KeyNotFoundException("Member not found");
            if (!member.IsActive) throw new InvalidOperationException("Member inactive");

            var activeLoans = member.Loans.Count(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.Overdue);
            if (activeLoans >= maxLoans) throw new InvalidOperationException("Member reached loan limit");

            var book = await _ctx.Books.FindAsync(req.BookId) ?? throw new KeyNotFoundException("Book not found");
            book.IssueOne();

            var days = req.Days ?? defaultDays;
            var loan = new Loan { BookId = book.Id, MemberId = member.Id, IssuedOn = DateTime.UtcNow, DueOn = DateTime.UtcNow.AddDays(days) };
            _ctx.Loans.Add(loan);
            await _ctx.SaveChangesAsync();
            return loan.Id;
        }

        public async Task ReturnAsync(int loanId)
        {
            var loan = await _ctx.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.Id == loanId)
                ?? throw new KeyNotFoundException("Loan not found");
            loan.MarkReturned();
            loan.Book.ReturnOne();
            await _ctx.SaveChangesAsync();
        }

        public async Task RenewAsync(int loanId, int extraDays)
        {
            var loan = await _ctx.Loans.FindAsync(loanId) ?? throw new KeyNotFoundException("Loan not found");
            loan.Renew(extraDays);
            await _ctx.SaveChangesAsync();
        }
    }
}
