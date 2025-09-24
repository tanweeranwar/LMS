namespace LibraryManagementApi.Domain
{
    public class Loan : BaseEntity
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public DateTime IssuedOn  { get; set; } = DateTime.UtcNow;
        public DateTime DueOn     { get; set; }
        public DateTime? ReturnedOn { get; set; }
        public LoanStatus Status  { get; set; } = LoanStatus.Active;

        public void MarkReturned()
        {
            if (Status == LoanStatus.Returned) return;
            ReturnedOn = DateTime.UtcNow;
            Status = LoanStatus.Returned;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Renew(int extraDays)
        {
            if (Status != LoanStatus.Active) throw new InvalidOperationException("Only active loans can be renewed");
            DueOn = DueOn.AddDays(extraDays);
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateOverdueFlag()
        {
            if (Status == LoanStatus.Active && DueOn < DateTime.UtcNow)
                Status = LoanStatus.Overdue;
        }
    }
}
