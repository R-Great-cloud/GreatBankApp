public class BankAccountDto
{
    public int AccountId { get; set; }
    public int CustomerId { get; set; }
    public decimal Balance { get; set; }
    public string Status { get; set; } = "";

    public static BankAccountDto FromEntity(BankAccount account)
    {
        return new BankAccountDto
        {
            AccountId = account.AccountId,
            CustomerId = account.CustomerId,
            Balance = account.Balance,
            Status = account.Status,
        };
    }
}