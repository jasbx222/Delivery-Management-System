using System;

namespace Delivery_Management_System.dto;

public class DeliveryResponse
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int DriverId { get; set; }
    public double EstimatedMinutes { get; set; }
    public DateTime? DeliveredAt { get; set; }
}
