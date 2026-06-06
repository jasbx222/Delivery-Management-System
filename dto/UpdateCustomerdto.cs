namespace Delivery_Management_System.dto;

/// <summary>
/// Represents the input payload used to update an existing customer.
/// </summary>
public class UpdateCustomerdto
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Address { get; set; } = null!;
}