namespace LibraryManagementApi.Dtos
{
    public record BookCreateDto(string Isbn, string Title, DateTime? PublishedOn, int TotalCopies, List<int>? AuthorIds);
    public record BookUpdateDto(string Title, DateTime? PublishedOn, int TotalCopies, List<int>? AuthorIds);
    public record BookListItemDto(int Id, string Isbn, string Title, int AvailableCopies);
    public record BookDetailDto(int Id, string Isbn, string Title, DateTime? PublishedOn, int TotalCopies, int AvailableCopies, List<string> Authors);
}
