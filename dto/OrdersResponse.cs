using Delivery_Management_System.DataBase;

namespace Delivery_Management_System.dto;


/// <summary>
/// Represents the response payload returned for an order record.
/// </summary>
public class OrdersResponse
{
 public int Id { get; set; }

    public int CustomerId { get; set; }

    public string Address { get; set; } = string.Empty;

    public double DistanceKm { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Delivery? Delivery { get; set; }
}