public class BankAccountService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ICustomerRepository _customerRepository;

    public BankAccountService(
     IBankAccountRepository bankAccountRepository,
     ICustomerRepository customerRepository)
    {
        _bankAccountRepository = bankAccountRepository;
        _customerRepository = customerRepository;
    }

    public async Task<TransferResult> TransferFundsAsync(
        int fromAccountId,
        int toAccountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (fromAccountId <= 0 || toAccountId <= 0)
        {
            return new TransferResult
            {
                Success = false,
                Message = "Invalid account ID."
            };
        }

        if (fromAccountId == toAccountId)
        {
            return new TransferResult
            {
                Success = false,
                Message = "Cannot transfer money to the same account."
            };
        }

        if (amount <= 0)
        {
            return new TransferResult
            {
                Success = false,
                Message = "Transfer amount must be greater than zero."
            };
        }

        bool success = await _bankAccountRepository.TransferFundsAsync(
            fromAccountId,
            toAccountId,
            amount,
            cancellationToken);

        return new TransferResult
        {
            Success = success,
            Message = success
                ? "Transfer completed successfully."
                : "Transfer failed: account not found or insufficient funds."
        };
    }

    public async Task<List<BankAccountDto>> GetAllBankAccountsAsync(
    CancellationToken cancellationToken = default)
    {
        List<BankAccount> accounts = await _bankAccountRepository.GetAllBankAccountsAsync(cancellationToken);
        return accounts
        .Select(BankAccountDto.FromEntity)
        .ToList();
    }

    public async Task<BankAccountDto?> GetBankAccountByIdAsync(
    int accountId,
    CancellationToken cancellationToken = default)
    {
        if (accountId <= 0)
        {
            return null;
        }

        BankAccount? account =
            await _bankAccountRepository.GetBankAccountByIdAsync(
                accountId, cancellationToken);

        if (account == null)
        {
            return null;
        }

        return BankAccountDto.FromEntity(account);
    }

    public async Task<List<BankAccountDto>> GetBankAccountsByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken = default)
    {
        if (customerId <= 0)
        {
            return new List<BankAccountDto>();
        }

        List<BankAccount> accounts =
            await _bankAccountRepository.GetBankAccountsByCustomerIdAsync(
                customerId, cancellationToken);

        return accounts
            .Select(BankAccountDto.FromEntity)
            .ToList();
    }

   
public async Task<BankAccountDto?> CreateBankAccountAsync(
    CreateBankAccountDto createDto,
    CancellationToken cancellationToken = default)
{
    if (createDto.CustomerId <= 0 || createDto.InitialDeposit < 0)
        return null;

    Customer? customer = await _customerRepository.GetByIdAsync(
        createDto.CustomerId,
        cancellationToken);

    if (customer == null)
        return null;

    BankAccount account = new BankAccount
    {
        CustomerId = createDto.CustomerId,
        Balance = createDto.InitialDeposit,
        Status = "Active"
    };

    bool success = await _bankAccountRepository.CreateAsync(
        account, cancellationToken);

    if (!success)
        return null;

    return BankAccountDto.FromEntity(account);
}


    public async Task<bool> DepositAsync(
        int accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (accountId <= 0 || amount <= 0)
            return false;

        return await _bankAccountRepository.DepositAsync(
            accountId, amount, cancellationToken);
    }

    public async Task<bool> WithdrawAsync(
        int accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (accountId <= 0 || amount <= 0)
            return false;

        return await _bankAccountRepository.WithdrawAsync(
            accountId, amount, cancellationToken);
    }

    public async Task<List<TransactionDto>> GetTransactionsAsync(
        int accountId,
        CancellationToken cancellationToken = default)
    {
        if (accountId <= 0)
            return new List<TransactionDto>();

        List<BankTransaction> transactions =
            await _bankAccountRepository.GetTransactionsAsync(
                accountId, cancellationToken);

        return transactions
            .Select(TransactionDto.FromEntity)
            .ToList();
    }


    public async Task<bool> FreezeAccountAsync(
        int accountId,
        CancellationToken cancellationToken = default)
    {
        if (accountId <= 0)
            return false;

        return await _bankAccountRepository.UpdateAccountStatusAsync(
            accountId,
            "Frozen",
            cancellationToken);
    }

    public async Task<bool> ActivateAccountAsync(
        int accountId,
        CancellationToken cancellationToken = default)
    {
        if (accountId <= 0)
            return false;

        return await _bankAccountRepository.UpdateAccountStatusAsync(
            accountId,
            "Active",
            cancellationToken);
    }

    public async Task<bool> CloseAccountAsync(
    int accountId,
    CancellationToken cancellationToken = default)
{
    if (accountId <= 0)
        return false;

    return await _bankAccountRepository.CloseAccountAsync(
        accountId, cancellationToken);
}
}
