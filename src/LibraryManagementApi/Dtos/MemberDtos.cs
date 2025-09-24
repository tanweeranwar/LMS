namespace LibraryManagementApi.Dtos
{
    public record MemberCreateDto(string MembershipNo, string FirstName, string LastName, string Email, string? Phone);
    public record MemberUpdateDto(string FirstName, string LastName, string Email, string? Phone, bool IsActive);
    public record MemberListItemDto(int Id, string MembershipNo, string FullName, bool IsActive);
    public record MemberDetailDto(int Id, string MembershipNo, string FirstName, string LastName, string Email, string? Phone, DateTime JoinedOn, bool IsActive);
}
