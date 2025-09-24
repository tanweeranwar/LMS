using LibraryManagementApi.Dtos;
using LibraryManagementApi.Domain;
using LibraryManagementApi.Utils;

namespace LibraryManagementApi.Services.Interfaces
{
    public interface ILoanService
    {
        Task<PagedResult<LoanListItemDto>> GetAsync(int? memberId, int? bookId, LoanStatus? status, int page, int pageSize);
        Task<int> IssueAsync(IssueRequestDto request);
        Task ReturnAsync(int loanId);
        Task RenewAsync(int loanId, int extraDays);
    }
}
