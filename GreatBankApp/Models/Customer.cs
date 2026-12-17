
public  class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";

    public ICollection<BankAccount> BankAccounts { get; set; }
    = new List<BankAccount>();
}