using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;
    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }


public async Task<List<Customer>> GetAllAsync(
    CancellationToken cancellationToken = default)
{
    return await _context.Customers
        .ToListAsync(cancellationToken);
}


public async Task<Customer?> GetByIdAsync(
    int customerId,
    CancellationToken cancellationToken = default)
{
    return await _context.Customers
        .FirstOrDefaultAsync(
            c => c.CustomerId == customerId,
            cancellationToken);
}

public async Task<List<Customer>> GetByCityAsync(
    string city,
    CancellationToken cancellationToken = default)
{
    return await _context.Customers
        .Where(c => c.City == city)
        .ToListAsync(cancellationToken);
}


public async Task<bool> AddAsync(
    Customer customer,
    CancellationToken cancellationToken = default)
{
    await _context.Customers.AddAsync(customer, cancellationToken);

    int rowsAffected = await _context.SaveChangesAsync(cancellationToken);

    return rowsAffected == 1;
}
public async Task<bool> UpdateCityAsync(
    int customerId,
    string city,
    CancellationToken cancellationToken = default)
{
    Customer? customer = await _context.Customers
        .FirstOrDefaultAsync(
            c => c.CustomerId == customerId,
            cancellationToken);

    if (customer == null)
    {
        return false;
    }

    customer.City = city;

    int rowsAffected = await _context.SaveChangesAsync(cancellationToken);

    return rowsAffected > 0;
}
public async Task<bool> DeleteAsync(
    int customerId,
    CancellationToken cancellationToken = default)
{
    Customer? customer = await _context.Customers
        .FirstOrDefaultAsync(
            c => c.CustomerId == customerId,
            cancellationToken);

    if (customer == null)
    {
        return false;
    }

    _context.Customers.Remove(customer);

    int rowsAffected = await _context.SaveChangesAsync(cancellationToken);

    return rowsAffected == 1;
}
}