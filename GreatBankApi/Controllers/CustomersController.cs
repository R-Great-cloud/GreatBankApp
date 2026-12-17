
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CustomerDto>>> GetAllCustomers()
    {
        List<CustomerDto> customers =
            await _customerService.GetAllCustomersAsync();

        return Ok(customers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid customer ID.");

        CustomerDto? customerDto =
            await _customerService.GetCustomerByIdAsync(id);

        if (customerDto == null)
            return NotFound("Customer not found.");

        return Ok(customerDto);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer(
        [FromBody] CreateCustomerDto createCustomerDto)
    {
        var result =
            await _customerService.CreateCustomerAsync(createCustomerDto);

        if (result == null)
            return BadRequest(
                "Unable to create customer. Check the supplied customer details.");

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.CustomerId },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCustomerCity(
        int id,
        [FromBody] UpdateCustomerDto updateCustomerDto)
    {
        if (id <= 0)
            return BadRequest("Invalid customer ID.");

        CustomerDto? existingCustomer =
            await _customerService.GetCustomerByIdAsync(id);

        if (existingCustomer == null)
            return NotFound("Customer not found.");

        bool success = await _customerService.UpdateCustomerAsync(
            id, updateCustomerDto);

        if (!success)
            return BadRequest("Unable to update customer. Check the supplied details.");

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid customer ID.");

        bool success = await _customerService.DeleteCustomerAsync(id);

        if (!success)
            return NotFound("Customer not found.");

        return NoContent();
    }
}
