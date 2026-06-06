/// <summary>
/// Defines the states an order can move through during delivery processing.
/// </summary>
public enum OrderStatus
{
    Pending = 0,
    Assigned = 1,
    OutForDelivery = 2,
    Delivered = 3,
    Cancelled = 4
}