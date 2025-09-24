using LibraryManagementApi.Domain;

namespace LibraryManagementApi.Dtos
{
    public record IssueRequestDto(int MemberId, int BookId, int? Days);
    public record LoanListItemDto(int Id, int BookId, string BookTitle, int MemberId, string MemberName, DateTime IssuedOn, DateTime DueOn, LoanStatus Status);
}
