using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using Microsoft.Data.SqlClient;

class Program
{
    static async Task Main(string[] args)
    {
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
                    await CustomerService.ViewAllCustomersAsync();
                    break;

                case 2:
                    await CustomerService.SearchCustomerByIdAsync();
                    break;

                case 3:
                    await CustomerService.AddCustomerAsync();
                    break;

                case 4:
                    await CustomerService.UpdateCustomerCityAsync();
                    break;

                case 5:
                    await CustomerService.DeleteCustomerAsync();
                    break;

                case 6:
                     await CustomerService.SearchCustomerByCityAsync();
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