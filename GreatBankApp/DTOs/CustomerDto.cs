public class CustomerDto
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";

        public static CustomerDto FromEntity(Customer customer)
    {
        return new CustomerDto
        {
            CustomerId = customer.CustomerId,
            Name = customer.Name,
            City = customer.City,
        };
    }
}