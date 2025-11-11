using Application.Dtos;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponseDto?> RegisterAsync(RegisterDto dto);
        Task<string?> LoginAsync(LoginDto dto);
        Task<List<UserListDto>> GetTenantUsersAsync(int tenantId);
        Task UpdateUserRoleAsync(UpdateUserRoleDto dto);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<bool> ResetPasswordAsync(ResetPasswordDto dto);

    }
}
