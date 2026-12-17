
using Moq;
using Xunit;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
        _service = new CustomerService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetCustomerByIdAsync_ReturnsCustomer_WhenCustomerExists()
    {
        // Arrange
        Customer customer = new Customer
        {
            CustomerId = 1,
            Name = "Rapheal",
            City = "Accra"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(customer);

        // Act
        CustomerDto? result = await _service.GetCustomerByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.CustomerId);
        Assert.Equal("Rapheal", result.Name);
        Assert.Equal("Accra", result.City);
    }

    [Fact]
    public async Task GetCustomerByIdAsync_ReturnsNull_WhenCustomerDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Customer?)null);

        // Act
        CustomerDto? result = await _service.GetCustomerByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateCustomerAsync_ReturnsNull_WhenNameIsEmpty()
    {
        // Arrange
        CreateCustomerDto dto = new CreateCustomerDto
        {
            Name = "",
            City = "Accra"
        };

        // Act
        CustomerDto? result = await _service.CreateCustomerAsync(dto);

        // Assert
        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Customer>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateCustomerAsync_ReturnsCustomer_WhenCreationSucceeds()
    {
        // Arrange
        CreateCustomerDto dto = new CreateCustomerDto
        {
            Name = "Rapheal",
            City = "Accra"
        };

        _repositoryMock
    .Setup(r => r.AddAsync(
        It.IsAny<Customer>(),
        It.IsAny<CancellationToken>()))
    .Callback<Customer, CancellationToken>(
        (customer, cancellationToken) =>
        {
            customer.CustomerId = 10;
        })
    .ReturnsAsync(true);

        // Act
        CustomerDto? result = await _service.CreateCustomerAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.CustomerId);
        Assert.Equal("Rapheal", result.Name);
    }

    [Fact]
    public async Task UpdateCustomerAsync_ReturnsFalse_WhenCityIsEmpty()
    {
        // Arrange
        UpdateCustomerDto dto = new UpdateCustomerDto
        {
            City = ""
        };

        // Act
        bool result = await _service.UpdateCustomerAsync(1, dto);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            r => r.UpdateCityAsync(It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteCustomerAsync_ReturnsFalse_WhenIdIsInvalid()
    {
        // Act
        bool result = await _service.DeleteCustomerAsync(0);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<int>()),
            Times.Never);
    }
}
