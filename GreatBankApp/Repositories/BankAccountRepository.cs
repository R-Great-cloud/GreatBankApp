using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public class BankAccountRepository : IBankAccountRepository
{
    private readonly AppDbContext _context;
    private readonly IDatabaseConnectionFactory _connectionFactory;

    public BankAccountRepository(
        AppDbContext context,
        IDatabaseConnectionFactory connectionFactory)
    {
        _context = context;
        _connectionFactory = connectionFactory;
    }

    public async Task<List<BankAccount>> GetAllBankAccountsAsync(
      CancellationToken cancellationToken = default)
    {
        return await _context.BankAccounts
            .ToListAsync(cancellationToken);
    }

    public async Task<BankAccount?> GetBankAccountByIdAsync(
    int accountId,
    CancellationToken cancellationToken = default)
    {
        return await _context.BankAccounts
            .FirstOrDefaultAsync(
                a => a.AccountId == accountId,
                cancellationToken);
    }

    public async Task<List<BankAccount>> GetBankAccountsByCustomerIdAsync(
    int customerId,
    CancellationToken cancellationToken = default)
    {
        return await _context.BankAccounts
            .Where(a => a.CustomerId == customerId)
            .ToListAsync(cancellationToken);
    }


public async Task<bool> CreateAsync(
    BankAccount account,
    CancellationToken cancellationToken = default)
{
    await _context.BankAccounts.AddAsync(account, cancellationToken);

    if (account.Balance > 0)
    {
        BankTransaction openingDeposit = new BankTransaction
        {
            BankAccount = account,
            Amount = account.Balance,
            TransactionType = "Deposit",
            TransactionDate = DateTime.UtcNow,
            TransferId = Guid.NewGuid()
        };

        await _context.Transactions.AddAsync(
            openingDeposit, cancellationToken);
    }

    int rowsAffected = await _context.SaveChangesAsync(
        cancellationToken);

    return rowsAffected > 0;
}



    public async Task<bool> DepositAsync(
        int accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        using SqlTransaction transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            string query =
                "UPDATE BankAccounts " +
                "SET Balance = Balance + @Amount " +
                "WHERE AccountId = @AccountId " +
                "AND Status = 'Active'";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;

            SqlParameter amountParameter =
                command.Parameters.Add("@Amount", SqlDbType.Decimal);

            amountParameter.Precision = 12;
            amountParameter.Scale = 2;
            amountParameter.Value = amount;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            if (rowsAffected != 1)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return false;
            }

            await InsertTransactionAsync(
                connection,
                transaction,
                accountId,
                amount,
                "Deposit",
                Guid.NewGuid(),
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return true;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }



    public async Task<bool> WithdrawAsync(
        int accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        using SqlTransaction transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            string query =
                "UPDATE BankAccounts " +
                "SET Balance = Balance - @Amount " +
                "WHERE AccountId = @AccountId " +
                "AND Balance >= @Amount " +
                "AND Status = 'Active'";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;

            SqlParameter amountParameter =
                command.Parameters.Add("@Amount", SqlDbType.Decimal);

            amountParameter.Precision = 12;
            amountParameter.Scale = 2;
            amountParameter.Value = amount;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            if (rowsAffected != 1)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return false;
            }

            await InsertTransactionAsync(
                connection,
                transaction,
                accountId,
                amount,
                "Withdrawal",
                Guid.NewGuid(),
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return true;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }


    public async Task<List<BankTransaction>> GetTransactionsAsync(
        int accountId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync(cancellationToken);
    }


    public async Task<bool> TransferFundsAsync(
        int fromAccountId,
        int toAccountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        using SqlConnection connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        using SqlTransaction transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            string debitQuery =
                "UPDATE BankAccounts " +
                "SET Balance = Balance - @Amount " +
                "WHERE AccountId = @FromAccountId " +
                "AND Balance >= @Amount " +
                "AND Status = 'Active'";

            using SqlCommand debitCommand =
                new SqlCommand(debitQuery, connection, transaction);

            debitCommand.Parameters.Add("@FromAccountId", SqlDbType.Int)
                .Value = fromAccountId;

            SqlParameter debitAmount =
                debitCommand.Parameters.Add("@Amount", SqlDbType.Decimal);

            debitAmount.Precision = 12;
            debitAmount.Scale = 2;
            debitAmount.Value = amount;

            int debitRows =
                await debitCommand.ExecuteNonQueryAsync(cancellationToken);

            if (debitRows != 1)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return false;
            }

            string creditQuery =
                "UPDATE BankAccounts " +
                "SET Balance = Balance + @Amount " +
                "WHERE AccountId = @ToAccountId " +
                "AND Status = 'Active'";

            using SqlCommand creditCommand =
                new SqlCommand(creditQuery, connection, transaction);

            creditCommand.Parameters.Add("@ToAccountId", SqlDbType.Int)
                .Value = toAccountId;

            SqlParameter creditAmount =
                creditCommand.Parameters.Add("@Amount", SqlDbType.Decimal);

            creditAmount.Precision = 12;
            creditAmount.Scale = 2;
            creditAmount.Value = amount;

            int creditRows =
                await creditCommand.ExecuteNonQueryAsync(cancellationToken);

            if (creditRows != 1)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return false;
            }

            Guid transferId = Guid.NewGuid();

            await InsertTransactionAsync(
                connection,
                transaction,
                fromAccountId,
                amount,
                "Withdrawal",
                transferId,
                cancellationToken);

            await InsertTransactionAsync(
                connection,
                transaction,
                toAccountId,
                amount,
                "Deposit",
                transferId,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return true;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }


    private static async Task InsertTransactionAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int accountId,
        decimal amount,
        string transactionType,
        Guid transferId,
        CancellationToken cancellationToken)
    {
        string query =
            "INSERT INTO Transactions " +
            "(AccountId, Amount, TransactionType, TransferId) " +
            "VALUES (@AccountId, @Amount, @TransactionType, @TransferId)";

        using SqlCommand command =
            new SqlCommand(query, connection, transaction);

        command.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;

        SqlParameter amountParameter =
            command.Parameters.Add("@Amount", SqlDbType.Decimal);

        amountParameter.Precision = 10;
        amountParameter.Scale = 2;
        amountParameter.Value = amount;

        command.Parameters.Add("@TransactionType", SqlDbType.VarChar, 20)
            .Value = transactionType;

        command.Parameters.Add("@TransferId", SqlDbType.UniqueIdentifier)
            .Value = transferId;

        int rowsAffected =
            await command.ExecuteNonQueryAsync(cancellationToken);

        if (rowsAffected != 1)
        {
            throw new InvalidOperationException(
                $"Failed to record {transactionType.ToLower()}.");
        }
    }

    public async Task<bool> UpdateAccountStatusAsync(
    int accountId,
    string status,
    CancellationToken cancellationToken = default)
    {
        int rowsAffected = await _context.BankAccounts
            .Where(a => a.AccountId == accountId &&
                        a.Status != "Closed")
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(a => a.Status, status),
                cancellationToken);

        return rowsAffected == 1;
    }

    public async Task<bool> CloseAccountAsync(
    int accountId,
    CancellationToken cancellationToken = default)
{
    int rowsAffected = await _context.BankAccounts
        .Where(a => a.AccountId == accountId
                    && a.Balance == 0
                    && a.Status != "Closed")
        .ExecuteUpdateAsync(
            setters => setters.SetProperty(a => a.Status, "Closed"),
            cancellationToken);

    return rowsAffected == 1;
}
}
