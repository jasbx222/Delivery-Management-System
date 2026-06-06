using Delivery_Management_System.Models;

namespace Delivery_Management_System.DataBase;
/// <summary>
/// Represents a customer in the delivery management system.
/// </summary>
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public List<Orders> Orders { get; set; } = new();
}