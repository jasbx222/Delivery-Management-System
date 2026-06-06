using AutoMapper;
using Delivery_Management_System.DataBase;
using Delivery_Management_System.dto;
using Delivery_Management_System.Interface.Admin.V1.Order;
using Delivery_Management_System.Models;
using DeliveryManagementSystem.Interface;
// using MovieRatingAPI.Interface;
namespace Delivery_Management_System.Repository.Admin.V1.Order;


/// <summary>
/// Implements order persistence and retrieval logic for the delivery system.
/// </summary>
public class OrderRepositorey : IOrder
{

    private readonly DataContext _context;

    private readonly IMapper _mapper;

    private readonly IConfiguration _configuration;

    private readonly ICacheService _cacheService;

    public OrderRepositorey(DataContext context, IMapper mapper, IConfiguration configuration, ICacheService cacheService)
    {
        _context = context;
        _mapper = mapper;
        _configuration = configuration;
        _cacheService = cacheService;
    }
    public Task<IEnumerable<OrdersResponse>> GetAllOrdersAsync<T>()
    {

        //check cache first
        var cachedOrders = _cacheService.GetData<List<OrdersResponse>>("all_orders").
            Result;
        if (cachedOrders != null)
        {
            Console.WriteLine("Returning cached orders");
            return Task.FromResult<IEnumerable<OrdersResponse>>(cachedOrders);
        }
        var orders = _context.Orders.Select(o => new OrdersResponse
        {
            Id = o.Id,
            CustomerId = o.CustomerId,
            Address = o.Address,
            Status = o.Status,
            DistanceKm = o.DistanceKm,
            CreatedAt = o.CreatedAt
        }).ToList();

        var response = orders.Select(o => _mapper.Map<OrdersResponse>(o)).ToList();
        // Cache the response for 5 minutes
        _cacheService.SetData("all_orders", response, _configuration.GetValue<TimeSpan>("redis:TimeSpan"));

        return Task.FromResult<IEnumerable<OrdersResponse>>(response);


    }
    public Task<OrdersResponse> CreateOrderAsync<T>(CreateOrderdto order)
    {
        if (order == null)
        {
            throw new ArgumentNullException(nameof(order));
        }

        var newOrder = new Orders
        {
            CustomerId = order.CustomerId,
            Address = order.Address,
            Status = order.Status,
            DistanceKm = order.DistanceKm,
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.AddAsync(newOrder);

        _context.SaveChangesAsync();

        var response = _mapper.Map<OrdersResponse>(newOrder);

        //remove cache after creating a new order
        _cacheService.RemoveData("all_orders");
        return Task.FromResult(response);






    }

    public Task<OrdersResponse?> DeleteOrderAsync<T>(int id)
    {
        var order = _context.Orders.FirstOrDefault(o => o.Id == id);
        if (order == null)
        {
            return Task.FromResult<OrdersResponse?>(null);
        }

        _context.Orders.Remove(order);
        _context.SaveChanges();

        var response = _mapper.Map<OrdersResponse>(order);
        // Remove cache after deleting an order
        _cacheService.RemoveData("all_orders");
        return Task.FromResult<OrdersResponse?>(response);
    }



    public Task<OrdersResponse?> GetOrderByIdAsync<T>(int id)
    {

        var cachedOrder = _cacheService.GetData<OrdersResponse>($"order_{id}").Result;
        if (cachedOrder != null)
        {
            Console.WriteLine($"Returning cached order with ID {id}");
            return Task.FromResult<OrdersResponse?>(cachedOrder);
        }
        var order = _context.Orders.FirstOrDefault(o => o.Id == id);
        if (order == null)
        {
            return Task.FromResult<OrdersResponse?>(null);
        }

        var response = _mapper.Map<OrdersResponse>(order);
        _cacheService.SetData($"order_{id}", response, _configuration.GetValue<TimeSpan>("redis:TimeSpan")); // Cache individual order for 5 minutes
        return Task.FromResult<OrdersResponse?>(response);
    }

    public Task<OrdersResponse?> UpdateOrderAsync<T>(int id, UpdateOrderdto order)
    {
        var existingOrder = _context.Orders.FirstOrDefault(o => o.Id == id);
        if (existingOrder == null)
        {
            return Task.FromResult<OrdersResponse?>(null);
        }

        existingOrder.CustomerId = order.CustomerId;
        existingOrder.Address = order.Address;
        existingOrder.Status = order.Status;
        existingOrder.DistanceKm = order.DistanceKm;

        _context.SaveChanges();

        var response = _mapper.Map<OrdersResponse>(existingOrder);
        //remove cache after updating an order
        _cacheService.RemoveData("all_orders"); // Invalidate cache for all orders since one
        return Task.FromResult<OrdersResponse?>(response);
    }
}