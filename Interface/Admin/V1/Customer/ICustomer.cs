namespace Delivery_Management_System.Interface.Admin.V1.Customer;
using Delivery_Management_System.DataBase;
using Delivery_Management_System.dto;
/// <summary>
/// Defines the contract for customer-related services.
/// </summary>
public interface ICustomer
{
  public  Task<IEnumerable<CustomerResponse>> GetAllCustomersAsync<T>();
  public  Task<CustomerResponse?> GetCustomerByIdAsync<T>(int id);
    public  Task<CustomerResponse> CreateCustomerAsync<T>(CreateCustomerdto customer);
    public  Task<CustomerResponse?> UpdateCustomerAsync<T>(int id, UpdateCustomerdto customer);
    public  Task<CustomerResponse?> DeleteCustomerAsync<T>(int id);
    public  Task<IEnumerable<OrdersResponse>> GetOrdersByCustomerIdAsync<T>(int customerId);

}