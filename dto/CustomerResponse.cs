using Delivery_Management_System.DataBase;
using Delivery_Management_System.Models;

namespace Delivery_Management_System.dto;


/// <summary>
/// Represents the response payload returned for a customer record.
/// </summary>
public class CustomerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone{get; set; } = null!;
    public string Address { get; set; } = null!;
      public List<Orders> Orders { get; set; } = new();
}
