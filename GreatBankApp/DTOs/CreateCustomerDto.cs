public class CreateCustomerDto
{
    public string Name { get; set; } = "";
    public string City { get; set; } = "";

    public static Customer ToEntity(CreateCustomerDto dto)
    {
        return new Customer
        {
            Name = dto.Name,
            City = dto.City
        };
    }

}