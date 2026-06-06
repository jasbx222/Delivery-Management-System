using System;
using System.ComponentModel.DataAnnotations;

namespace Delivery_Management_System.dto;

public class UpdateDeliverydto
{
    [Required]
    public int DriverId { get; set; }
    
    [Required]
    public double EstimatedMinutes { get; set; }
    
    public DateTime? DeliveredAt { get; set; }
}
