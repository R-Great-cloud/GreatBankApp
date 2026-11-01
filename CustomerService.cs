using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

public static class CustomerService
{
    private static List<Customer> GetAllCustomers()
    {
        List<Customer> customers = new List<Customer>();
        using SqlConnection connection = Database.GetConnection();
        try
        {
            connection.Open();
            string query =
            "SELECT CustomerId, Name, City FROM Customers ";

            using SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Customer customer = new Customer()
                {
                    CustomerId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    City = reader.GetString(2)
                };
                customers.Add(customer);
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
        }
        return customers;
    }
    public static void ViewAllCustomers()
    {
        try
        {
            List<Customer> customers = GetAllCustomers();
            Console.WriteLine("---- All Customers ----");
            foreach (Customer customer in customers)
            {
                Console.WriteLine($"{customer.CustomerId} | {customer.Name} | {customer.City}");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
        }
    }

    public static void SearchCustomersByCity()
    {
        List<Customer> customers = GetAllCustomers();
        Console.Write("Enter City: ");
        string city = Console.ReadLine() ?? "";

        List<Customer> result = customers
        .Where(c => c.City.Equals(city, StringComparison.OrdinalIgnoreCase) )
        .ToList();

        if( result.Count == 0)
        {
            Console.WriteLine("No customer found in that city");
        }

        foreach(Customer customer in result)
        {
            Console.WriteLine($"{customer.CustomerId} | {customer.Name} | {customer.City}");
        }
    }

    public static void SearchCustomersById()
    {
        Console.WriteLine("Enter customer Id");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int customerId) || customerId <= 0)
        {
            Console.WriteLine("Please enter a valid customer ID.");
            return;
        }

        using SqlConnection connection = Database.GetConnection();
        try
        {
            connection.Open();
            string query =
            "SELECT CustomerId, Name, City FROM Customers " +
            "WHERE CustomerId = @CustomerId";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CustomerID", customerId);

            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Console.WriteLine("\n---- Customer Found ----");
                Console.WriteLine($"ID: {reader["CustomerId"]}");
                Console.WriteLine($"Name: {reader["Name"]}");
                Console.WriteLine($"City: {reader["City"]}");
            }
            else
            {
                Console.WriteLine("Customer not found.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
        }

    }

    public static void AddCustomer()
    {
        Console.WriteLine("Enter customer name");
        string name = Console.ReadLine() ?? "";
        Console.WriteLine("Enter customer city");
        string city = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("Name and city are required.");
            return;
        }

        using SqlConnection connection = Database.GetConnection();

        try
        {
            connection.Open();

            string query =
            "INSERT INTO Customers (Name, City) " +
            "VALUES (@Name, @City)";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@City", city);

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine("Customer added successfully.");
            }
            else
            {
                Console.WriteLine("Customer was not added.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
        }

    }

    public static void UpdateCustomerCity()
    {
        Console.WriteLine("Enter customer Id: ");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int customerid) || customerid <= 0)
        {
            Console.WriteLine("please enter a valid customer Id.");
            return;
        }

        Console.WriteLine("Enter the new city: ");
        string city = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("City is required.");
            return;
        }
        using SqlConnection connection = Database.GetConnection();

        try
        {
            connection.Open();

            string query =
            "UPDATE Customers " +
            "SET City = @City " +
            "WHERE CustomerId = @Customerid";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@City", city);
            command.Parameters.AddWithValue("@CustomerId", customerid);

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine("Customer city updated successfully.");
            }
            else
            {
                Console.WriteLine("Customer not found.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
        }
    }

    public static void DeleteCustomer()
    {
        Console.WriteLine("Enter customer ID to delete.");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int customerid) || customerid <= 0)
        {
            Console.WriteLine("Please enter a valid customer ID.");
            return;
        }

        Console.WriteLine("Are you sure you want to delete this customer? (yes/no): ");
        string confirmation = Console.ReadLine() ?? "";

        if (!confirmation.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        using SqlConnection connection = Database.GetConnection();

        try
        {
            connection.Open();
            string query =
            "DELETE FROM Customers " +
            "WHERE CustomerId = @CustomerId ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CustomerId", customerid);

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine("Customer deleted successfully.");
            }
            else
            {
                Console.WriteLine("Customer not found.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
        }
    }

}