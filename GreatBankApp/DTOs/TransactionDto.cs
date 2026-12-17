public class TransactionDto
{
    public int TransactionId { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = "";
    public DateTime TransactionDate { get; set; }
    public Guid? TransferId { get; set; }

    public static TransactionDto FromEntity(BankTransaction transaction)
    {
        return new TransactionDto
        {
            TransactionId = transaction.TransactionId,
            AccountId = transaction.AccountId,
            Amount = transaction.Amount,
            TransactionType = transaction.TransactionType,
            TransactionDate = transaction.TransactionDate,
            TransferId = transaction.TransferId
        };
    }
}