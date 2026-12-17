using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

public class CustomerService
{
    private readonly ICustomerRepository _customerRepository;
    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task ViewAllCustomersAsync()
    {
        List<Customer> customers =
    await _customerRepository.GetAllAsync();

        List<CustomerDto> customerDtos = customers
        .Select(CustomerDto.FromEntity)
        .ToList();

        Console.WriteLine("---- All Customers ----");

        foreach (var customer in customerDtos)
        {
            Console.WriteLine(
                $"{customer.CustomerId} | {customer.Name} | {customer.City}");
        }
    }
    public async Task SearchCustomerByCityAsync()
    {
        Console.Write("Enter City: ");
        string city = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("City is required.");
            return;
        }

        List<Customer> customers =
            await _customerRepository.GetByCityAsync(city);

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found in that city.");
            return;
        }

        foreach (Customer customer in customers)
        {
            Console.WriteLine(
                $"{customer.CustomerId} | {customer.Name} | {customer.City}");
        }
    }

    public async Task SearchCustomerByIdAsync()
    {
        Console.Write("Enter customer ID: ");

        if (!int.TryParse(Console.ReadLine(), out int customerId)
            || customerId <= 0)
        {
            Console.WriteLine("Please enter a valid customer ID.");
            return;
        }

        Customer? customer =
            await _customerRepository.GetByIdAsync(customerId);

        if (customer == null)
        {
            Console.WriteLine("Customer not found.");
            return;
        }

        Console.WriteLine(
            $"{customer.CustomerId} | {customer.Name} | {customer.City}");
    }

    public async Task AddCustomerAsync()
    {
        Console.Write("Enter customer name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter customer city: ");
        string city = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("Name and city are required.");
            return;
        }

        var dto = new CreateCustomerDto
        {
            Name = name,
            City = city
        };

        Customer customer = CreateCustomerDto.ToEntity(dto);

        bool success = await _customerRepository.AddAsync(customer);

        Console.WriteLine(success
            ? "Customer added successfully."
            : "Customer was not added.");
    }

    public async Task UpdateCustomerCityAsync()
    {
        Console.Write("Enter customer ID: ");

        if (!int.TryParse(Console.ReadLine(), out int customerId)
            || customerId <= 0)
        {
            Console.WriteLine("Please enter a valid customer ID.");
            return;
        }

        Console.Write("Enter the new city: ");
        string city = Console.ReadLine() ?? "";

        var dto = new UpdateCustomerDto
        {
            City = city
        };

        if (string.IsNullOrWhiteSpace(dto.City))
        {
            Console.WriteLine("City is required.");
            return;
        }

        bool success =
            await _customerRepository.UpdateCityAsync(customerId, dto.City);

        Console.WriteLine(success
            ? "Customer city updated successfully."
            : "Customer not found or city was unchanged.");
    }

    public async Task DeleteCustomerAsync()
    {
        Console.Write("Enter customer ID to delete: ");

        if (!int.TryParse(Console.ReadLine(), out int customerId)
            || customerId <= 0)
        {
            Console.WriteLine("Please enter a valid customer ID.");
            return;
        }

        Console.Write("Are you sure you want to delete this customer? (yes/no): ");
        string confirmation = Console.ReadLine() ?? "";

        if (!confirmation.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        bool success = await _customerRepository.DeleteAsync(customerId);

        Console.WriteLine(success
            ? "Customer deleted successfully."
            : "Customer not found.");
    }

    public async Task<List<CustomerDto>> GetAllCustomersAsync()
    {
        List<Customer> customers =
            await _customerRepository.GetAllAsync();

        return customers
            .Select(CustomerDto.FromEntity)
            .ToList();
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(int customerId)
    {
        Customer? customer = await _customerRepository.GetByIdAsync(customerId);

        if (customer == null)
        {
            return null;
        }
        CustomerDto? customerDto = CustomerDto.FromEntity(customer);
        return customerDto;
    }

    public async Task<CustomerDto?> CreateCustomerAsync(CreateCustomerDto customerDto)
    {
        if (string.IsNullOrWhiteSpace(customerDto.Name) || string.IsNullOrWhiteSpace(customerDto.City))
        {
            return null;
        }

        Customer customer = CreateCustomerDto.ToEntity(customerDto);
        bool success = await _customerRepository.AddAsync(customer);
        if (!success)
        {
            return null;
        }
        CustomerDto createdCustomer = CustomerDto.FromEntity(customer);
        return createdCustomer;
    }

    public async Task<bool> UpdateCustomerAsync(int customerId, UpdateCustomerDto updateCustomerDto)
    {
        if (string.IsNullOrWhiteSpace(updateCustomerDto.City))
        {
            return false;
        }

        bool success = await _customerRepository.UpdateCityAsync(customerId, updateCustomerDto.City);
        return success;
    }

    public async Task<bool> DeleteCustomerAsync(int customerId)
    {
        if (customerId <= 0)
        {
            return false;
        }

        bool success = await _customerRepository.DeleteAsync(customerId);
        if (!success)
        {
            return false;
        }
        return true;
    }

}
