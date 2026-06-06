using System.ComponentModel.DataAnnotations;

namespace Delivery_Management_System.dto;

public class UpdateDriverdto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}
