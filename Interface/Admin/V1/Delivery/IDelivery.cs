using System.Collections.Generic;
using System.Threading.Tasks;
using Delivery_Management_System.dto;

namespace Delivery_Management_System.Interface.Admin.V1.Delivery;

/// <summary>
/// Defines the contract for delivery-related services.
/// </summary>
public interface IDelivery
{
    Task<IEnumerable<DeliveryResponse>> GetAllDeliveriesAsync<T>();
    Task<DeliveryResponse?> GetDeliveryByIdAsync<T>(int id);
    Task<DeliveryResponse> CreateDeliveryAsync<T>(CreateDeliverydto delivery);
    Task<DeliveryResponse?> UpdateDeliveryAsync<T>(int id, UpdateDeliverydto delivery);
    Task<DeliveryResponse?> DeleteDeliveryAsync<T>(int id);
}
