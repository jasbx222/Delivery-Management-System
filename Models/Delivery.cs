using Delivery_Management_System.Models;

namespace Delivery_Management_System.DataBase;
/// <summary>
/// Represents the delivery assignment linked to an order.
/// </summary>
public class Delivery
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public  Orders Order { get; set; } = null!;

    public int DriverId { get; set; }
    public Driver Driver { get; set; } = null!;

    public double EstimatedMinutes { get; set; }

    public DateTime? DeliveredAt { get; set; }
}