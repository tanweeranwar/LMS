namespace LibraryManagementApi.Domain
{
    public class Member : Person
    {
        public string MembershipNo { get; set; } = string.Empty;
        public DateTime JoinedOn { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
