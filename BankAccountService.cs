using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

public static class BankAccountService
{
    public static async Task TransferFundsAsync(int fromAccountId,
    int toAccountId,
    decimal amount,
    CancellationToken cancellationToken = default)
    {
        if (fromAccountId <= 0 || toAccountId <= 0)
        {
            Console.WriteLine("Invalid account ID.");
            return;
        }

        if (fromAccountId == toAccountId)
        {
            Console.WriteLine("Cannot transfer money to the same account.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Transfer amount must be greater than zero.");
            return;
        }

        using SqlConnection connection = Database.GetConnection();
        try
        {
            await connection.OpenAsync(cancellationToken);
            using SqlTransaction transaction = connection.BeginTransaction();
            string debitQuery =
            "UPDATE BankAccounts " +
            "SET Balance = Balance - @Amount " +
            "WHERE AccountId = @FromAccountId " +
            "AND Balance >= @Amount";

            using SqlCommand command = new SqlCommand(debitQuery, connection);
            command.Transaction = transaction;

            command.Parameters.Add("@FromAccountId", SqlDbType.Int).Value = fromAccountId;

            SqlParameter amountParameter =
            command.Parameters.Add("@Amount", SqlDbType.Decimal);

            amountParameter.Precision = 10;
            amountParameter.Scale = 2;
            amountParameter.Value = amount;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            if (rowsAffected != 1)
            {
                transaction.Rollback();

                Console.WriteLine(
                    "Debit failed: account not found or insufficient funds."
                );

                return;
            }

            Console.WriteLine("Debit succeeded.");

            string creditQuery =
            "UPDATE BankAccounts " +
            "SET Balance = Balance + @amount " +
            "WHERE AccountId = @ToAccountId ";

            using SqlCommand creditCommand = new SqlCommand(creditQuery, connection);
            creditCommand.Transaction = transaction;

            creditCommand.Parameters.Add("@ToAccountid", SqlDbType.Int).Value = toAccountId;
            SqlParameter creditParameter = creditCommand.Parameters.Add("@Amount", SqlDbType.Decimal);

            creditParameter.Precision = 10;
            creditParameter.Scale = 2;
            creditParameter.Value = amount;

            int creditrowsAffected = await creditCommand.ExecuteNonQueryAsync(cancellationToken);

            if (creditrowsAffected != 1)
            {
                transaction.Rollback();
                Console.WriteLine("Credit failed: account not found or insufficient funds.");
                return;
            }
            Console.WriteLine("Credit Succeeded");
            await transaction.CommitAsync(cancellationToken);

            Console.WriteLine("Transfer completed successfully.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Transfer cancelled.");
            throw;
        }
        catch (SqlException ex)
        {
            
            Console.WriteLine($"Database error: {ex.Message}");
        }
    }
}