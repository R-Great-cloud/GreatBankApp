
public interface IBankAccountRepository
{
     Task<List<BankAccount>> GetAllBankAccountsAsync(
        CancellationToken cancellationToken = default);

    Task<BankAccount?> GetBankAccountByIdAsync(
    int accountId,
    CancellationToken cancellationToken = default);

    Task<List<BankAccount>> GetBankAccountsByCustomerIdAsync(
    int customerId,
    CancellationToken cancellationToken = default);

    Task<bool> CreateAsync(
    BankAccount account,
    CancellationToken cancellationToken = default);
    Task<bool> TransferFundsAsync(
        int fromAccountId,
        int toAccountId,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<bool> DepositAsync(
    int accountId,
    decimal amount,
    CancellationToken cancellationToken = default);

    Task<bool> WithdrawAsync(
    int accountId,
    decimal amount,
    CancellationToken cancellationToken = default);

    Task<List<BankTransaction>> GetTransactionsAsync(
    int accountId,
    CancellationToken cancellationToken = default);

    Task<bool> UpdateAccountStatusAsync(
    int accountId,
    string status,
    CancellationToken cancellationToken = default);

    Task<bool> CloseAccountAsync(
    int accountId,
    CancellationToken cancellationToken = default);
}
