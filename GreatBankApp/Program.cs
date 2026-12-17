using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;


class Program
{
    static async Task Main(string[] args)
    {

        var services = new ServiceCollection();
        services.AddScoped<IDatabaseConnectionFactory, DatabaseConnectionFactory>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IBankAccountRepository, BankAccountRepository>();
        services.AddScoped<BankAccountService>();
        services.AddScoped<CustomerService>();
        services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(Database.ConnectionString));
        var serviceProvider = services.BuildServiceProvider();

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider
    .GetRequiredService<AppDbContext>();

bool canConnect = await dbContext.Database.CanConnectAsync();

Console.WriteLine(canConnect
    ? "EF Core connected successfully!"
    : "EF Core could not connect to the database.");

        BankAccountService bankService =
            scope.ServiceProvider.GetRequiredService<BankAccountService>();

        var customerService =
            scope.ServiceProvider.GetRequiredService<CustomerService>();

        int choice = -1;
        while (choice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("==== GREAT BANK ====");
            Console.WriteLine("1. View all customers");
            Console.WriteLine("2. Search customers by ID");
            Console.WriteLine("3. Add Customers");
            Console.WriteLine("4. Update customer city");
            Console.WriteLine("5. Delete customer");
            Console.WriteLine("6. Search customers by city");
            Console.WriteLine("7. Transfer");
            Console.WriteLine("0. Exit");
            Console.WriteLine("Choose an option: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                choice = -1;
                continue;
            }

            switch (choice)
            {
                case 1:
                    await customerService.ViewAllCustomersAsync();
                    break;

                case 2:
                    await customerService.SearchCustomerByIdAsync();
                    break;

                case 3:
                    await customerService.AddCustomerAsync();
                    break;

                case 4:
                    await customerService.UpdateCustomerCityAsync();
                    break;

                case 5:
                    await customerService.DeleteCustomerAsync();
                    break;

                case 6:
                    await customerService.SearchCustomerByCityAsync();
                    break;

                case 7:
                    Console.Write("Enter accountid: ");
                    bool acc1 = int.TryParse(Console.ReadLine(), out int fromAccountId);
                    Console.Write("Enter amount: ");
                    bool am = decimal.TryParse(Console.ReadLine(), out decimal amount);
                    Console.Write("Enter accountid 2: ");
                    bool acc2 = int.TryParse(Console.ReadLine(), out int toAccountId);
                    TransferResult result = await bankService.TransferFundsAsync(fromAccountId,
                     toAccountId, amount);
                    Console.WriteLine(result.Message);
                    break;

                case 0:
                    Console.WriteLine("Thank you for using Great Bank!");
                    break;

                default:
                    Console.WriteLine("Inavlid option, choose 0-5.");
                    break;

            }
        }
    }

}