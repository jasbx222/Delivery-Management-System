using Delivery_Management_System.dto;

namespace Delivery_Management_System.Interface.Admin.V1.Order;


/// <summary>
/// Defines the contract for order-related business operations.
/// </summary>
public interface IOrder
{
    public Task<IEnumerable<OrdersResponse>> GetAllOrdersAsync<T>();

    public Task<OrdersResponse?> GetOrderByIdAsync<T>(int id);

    public Task<OrdersResponse> CreateOrderAsync<T>(CreateOrderdto order);

    public Task<OrdersResponse?> UpdateOrderAsync<T>(int id, UpdateOrderdto order);

    public Task<OrdersResponse?> DeleteOrderAsync<T>(int id);
}