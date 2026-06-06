using System.Threading.Tasks;
using Delivery_Management_System.dto;

namespace Delivery_Management_System.Interface.Admin.V1.Auth;

/// <summary>
/// Defines the contract for authentication services.
/// </summary>
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
