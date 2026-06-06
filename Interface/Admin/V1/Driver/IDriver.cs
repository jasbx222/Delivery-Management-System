using System.Collections.Generic;
using System.Threading.Tasks;
using Delivery_Management_System.dto;

namespace Delivery_Management_System.Interface.Admin.V1.Driver;

/// <summary>
/// Defines the contract for driver-related services.
/// </summary>
public interface IDriver
{
    Task<IEnumerable<DriverResponse>> GetAllDriversAsync<T>();
    Task<DriverResponse?> GetDriverByIdAsync<T>(int id);
    Task<DriverResponse> CreateDriverAsync<T>(CreateDriverdto driver);
    Task<DriverResponse?> UpdateDriverAsync<T>(int id, UpdateDriverdto driver);
    Task<DriverResponse?> DeleteDriverAsync<T>(int id);
}
