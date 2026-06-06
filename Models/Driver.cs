namespace Delivery_Management_System.DataBase;
/// <summary>
/// Represents a driver available for delivery assignments.
/// </summary>
public class Driver
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;

    public List<Delivery> Deliveries { get; set; } = new();
}