using System.Collections.Generic;
using System.Threading.Tasks;
using Delivery_Management_System.dto;
using Delivery_Management_System.Interface.Admin.V1.Customer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Delivery_Management_System.Controller.Admin.V1.Customer;

/// <summary>
/// Handles customer management operations for the admin API.
/// </summary>
[ApiController]
[Route("api/v1/customers")]
[Authorize]
public class CustomerController : ControllerBase
{
    // This is a placeholder for the CustomerController. The actual implementation will depend on the specific requirements and architecture of the application.

    private readonly ICustomer _customerService;
    public CustomerController(
        ICustomer customerService
    )
    {
        _customerService = customerService;
        // Constructor logic here
    }


    // Action methods for handling customer-related requests will go here. For example:

    /// <summary>
    /// Returns all registered customers.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerResponse>>> GetAllCustomers()
    {
        var customers = await _customerService.GetAllCustomersAsync<CustomerResponse>();
        return Ok(customers);
    }


    /// <summary>
    /// Gets all orders linked to a specific customer.
    /// </summary>
    [HttpGet("{id}/orders")]
    public async Task<ActionResult<IEnumerable<OrdersResponse>>> GetOrdersByCustomerId(int id)
    {
        var orders = await _customerService.GetOrdersByCustomerIdAsync<OrdersResponse>(id);
        return Ok(orders);
    }

    /// <summary>
    /// Creates a new customer record.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> CreateCustomer([FromBody] CreateCustomerdto customer)
    {
        var createdCustomer = await _customerService.CreateCustomerAsync<CustomerResponse>(customer);
        return CreatedAtAction(nameof(GetAllCustomers), new { id = createdCustomer.Id }, createdCustomer);
    }

    /// <summary>
    /// Returns a single customer by its identifier.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerResponse>> GetCustomerById(int id)
    {
        var customer = await _customerService.GetCustomerByIdAsync<CustomerResponse>(id);
        if (customer == null)
        {
            return NotFound();
        }
        return Ok(customer);
    }


    /// <summary>
    /// Updates the details of an existing customer.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerResponse>> UpdateCustomer(int id, [FromBody] UpdateCustomerdto customer)
    {
        var updatedCustomer = await _customerService.UpdateCustomerAsync<CustomerResponse>(id, customer);
        if (updatedCustomer == null)
        {
            return NotFound();
        }
        return Ok(updatedCustomer);
    }
    /// <summary>
    /// Deletes a customer record from the system.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteCustomer(int id)
    {
        var deleted = await _customerService.DeleteCustomerAsync<bool>(id);

        return Ok(deleted);
    }
}