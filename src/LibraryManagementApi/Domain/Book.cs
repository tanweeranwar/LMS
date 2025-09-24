namespace LibraryManagementApi.Domain
{
    public class Book : BaseEntity
    {
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime? PublishedOn { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public ICollection<Author> Authors { get; set; } = new List<Author>();

        public void IssueOne()
        {
            if (AvailableCopies <= 0) throw new InvalidOperationException("No copies available");
            AvailableCopies--; UpdatedAt = DateTime.UtcNow;
        }
        public void ReturnOne()
        {
            if (AvailableCopies >= TotalCopies) return;
            AvailableCopies++; UpdatedAt = DateTime.UtcNow;
        }
    }
}
