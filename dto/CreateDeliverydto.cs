using System.ComponentModel.DataAnnotations;

namespace Delivery_Management_System.dto;

public class CreateDeliverydto
{
    [Required]
    public int OrderId { get; set; }
    
    [Required]
    public int DriverId { get; set; }
    
    [Required]
    public double EstimatedMinutes { get; set; }
}
