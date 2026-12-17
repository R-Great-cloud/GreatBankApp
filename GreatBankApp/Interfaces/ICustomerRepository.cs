
public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Customer?> GetByIdAsync(
        int customerId,
        CancellationToken cancellationToken = default);

    Task<List<Customer>> GetByCityAsync(
        string city,
        CancellationToken cancellationToken = default);

    Task<bool> AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateCityAsync(
        int customerId,
        string city,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int customerId,
        CancellationToken cancellationToken = default);
}
