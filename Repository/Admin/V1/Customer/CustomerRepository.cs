namespace Delivery_Management_System.Repository.Admin.V1.Customer;

using Delivery_Management_System.DataBase;
using Delivery_Management_System.Interface.Admin.V1.Customer;
using Delivery_Management_System.dto;
using AutoMapper;
// using MovieRatingAPI.Interface;
using Delivery_Management_System.Models;
using DeliveryManagementSystem.Interface;

/// <summary>
/// Implements customer data access and business operations.
/// </summary>
public class CustomerRepository : ICustomer
{
    private readonly DataContext _context;

    private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly IConfiguration _configuration;

    public CustomerRepository(DataContext context, IMapper mapper, IConfiguration configuration, ICacheService cacheService)
    {
        _context = context;
        _mapper = mapper;
        _configuration = configuration;
        _cacheService = cacheService;
    }

    public Task<IEnumerable<CustomerResponse>> GetAllCustomersAsync<T>()
    {

        // Try to get cached data
        var cachedCustomers = _cacheService.GetData<List<CustomerResponse>>("all_customers").Result;
        if (cachedCustomers != null)        {

            Console.WriteLine("Returning cached customers");
            return Task.FromResult<IEnumerable<CustomerResponse>>(cachedCustomers);
        }
        Console.WriteLine("Fetching customers from database");
        var customers = _context.Customers.Select(c => new CustomerResponse
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            Address = c.Address,
           
        }).ToList();

        

        var response = customers.Select(c => _mapper.Map<CustomerResponse>(c)).ToList();
        // Cache the response for 5 minutes
        _cacheService.SetData("all_customers", response, _configuration.GetValue<TimeSpan>("redis:TimeSpan"));
        return Task.FromResult<IEnumerable<CustomerResponse>>(response);
    }

//get all orders for specific customer
          public Task<IEnumerable<OrdersResponse>> GetOrdersByCustomerIdAsync<T>(int customerId)
    {
        //eager loading
        var orders = _context.Orders.Where(o => o.CustomerId == customerId).ToList();
        var response = orders.Select(o => _mapper.Map<OrdersResponse>(o)).ToList();
        return Task.FromResult<IEnumerable<OrdersResponse>>(response);
    }

    public Task<CustomerResponse> CreateCustomerAsync<T>(CreateCustomerdto customer)
    {
        if (customer == null)
        {
            throw new ArgumentNullException(nameof(customer));
        }

        var newCustomer = new Customer
        {
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address
        };

        _context.Customers.Add(newCustomer);
        _context.SaveChanges();

        _cacheService.RemoveData("all_customers"); // Invalidate cache after creating a new customer


        var response = _mapper.Map<CustomerResponse>(newCustomer);
        return Task.FromResult(response);


    }

    public Task<CustomerResponse?> GetCustomerByIdAsync<T>(int id)
    {
       var cachedCustomer = _cacheService.GetData<CustomerResponse>($"customer_{id}").Result;
        if (cachedCustomer != null)
        {
            Console.WriteLine($"Returning cached customer with ID {id}");
            return Task.FromResult<CustomerResponse?>(cachedCustomer);
        }
        var customer = _context.Customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
        {
            return Task.FromResult<CustomerResponse?>(null);
        }

        var response = _mapper.Map<CustomerResponse>(customer);
        _cacheService.SetData($"customer_{id}", response, TimeSpan.FromMinutes(5)); // Cache individual customer for 5 minutes
        return Task.FromResult<CustomerResponse?>(response);
    }
    public Task<CustomerResponse?> UpdateCustomerAsync<T>(int id, UpdateCustomerdto customer)
    {
        var existingCustomer = _context.Customers.FirstOrDefault(c => c.Id == id);
        if (existingCustomer == null)
        {
            return Task.FromResult<CustomerResponse?>(null);
        }

        existingCustomer.Name = customer.Name;
        existingCustomer.Email = customer.Email;
        existingCustomer.Phone = customer.Phone;
        existingCustomer.Address = customer.Address;

        _context.SaveChanges();

        _cacheService.RemoveData("all_customers"); // Invalidate cache after updating a customer
        _cacheService.RemoveData($"customer_{id}"); // Invalidate cache for the specific customer

        var response = _mapper.Map<CustomerResponse>(existingCustomer);
        return Task.FromResult<CustomerResponse?>(response);
    }
    public Task<CustomerResponse?> DeleteCustomerAsync<T>(int id)
    {
        var customer = _context.Customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
        {
            return Task.FromResult<CustomerResponse?>(null);
        }

        _context.Customers.Remove(customer);
        _context.SaveChanges();

        var response = new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address
        };
        _cacheService.RemoveData("all_customers"); // Invalidate cache after deleting a customer
        _cacheService.RemoveData($"customer_{id}"); // Invalidate cache for the specific

        return Task.FromResult<CustomerResponse?>(response);

    }







}