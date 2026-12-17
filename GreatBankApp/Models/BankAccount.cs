public class BankAccount
{
    public int AccountId { get; set; }
    public int CustomerId { get; set; }
    public decimal Balance { get; set; }

    public string Status { get; set; } = "Active";

    public Customer Customer { get; set; } = null!;

    public ICollection<BankTransaction> Transactions { get; set; }
        = new List<BankTransaction>();
}