using Delivery_Management_System.DataBase;

namespace Delivery_Management_System.Models;

/// <summary>
/// Represents a delivery order and its current lifecycle state.
/// </summary>
public class Orders
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string Address { get; set; } = string.Empty;

    public double DistanceKm { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Delivery? Delivery { get; set; }
}