
public class BankTransaction
{
    public int TransactionId { get; set; }

    public int AccountId { get; set; }

    public decimal Amount { get; set; }

    public DateTime TransactionDate { get; set; }

    public string TransactionType { get; set; } = "";

    public Guid? TransferId { get; set; }

    public BankAccount BankAccount { get; set; } = null!;
}
