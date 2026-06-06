namespace Delivery_Management_System.dto;


/// <summary>
/// Represents the input payload used to create a new delivery order.
/// </summary>
public class CreateOrderdto
{
  
    public int CustomerId { get; set; }

    public string Address { get; set; } = string.Empty;

    public double DistanceKm { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


}