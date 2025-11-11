using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var token = await authService.RegisterAsync(dto);
            if (token == null) return BadRequest("User already exists");

            return Ok(token);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await authService.LoginAsync(dto);
            if (token == null) return Unauthorized();

            return Ok(token);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("tenant-users")]
        public async Task<IActionResult> GetTenantUsers()
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            if (string.IsNullOrEmpty(tenantId))
                return BadRequest("Tenant ID not found in token");

            var users = await authService.GetTenantUsersAsync(int.Parse(tenantId));
            return Ok(users);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update-role")]
        public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleDto dto)
        {
            await authService.UpdateUserRoleAsync(dto);
            return Ok(new { message = "User role updated successfully" });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var success = await authService.ForgotPasswordAsync(dto);
            return success ? Ok(new { message = "Reset link sent." }) : NotFound("User not found.");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var success = await authService.ResetPasswordAsync(dto);
            return success ? Ok(new { message = "Password reset successfully." }) : BadRequest("Invalid or expired token.");
        }


        [Authorize]
        [HttpGet]
        public IActionResult AuthenticatedEndpoint()
        {
            var tenantId = User.FindFirst("tenantId")?.Value;
            var username = User.FindFirst("username")?.Value;

            return Ok(new
            {
                Message = "You are Authorized!",
                Username = username,
                TenantId = tenantId
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult AdminEndpoint()
        {
            var tenantIdFromJwt = User.FindFirst("tenantId")?.Value;
            //var tenantIdFromHeader = HttpContext.Items["TenantId"]?.ToString();

            return Ok(new
            {
                Message = "You are an Admin!",
                TenantFromJwt = tenantIdFromJwt,
                //TenantFromHeader = tenantIdFromHeader
            });
        }
    }
}
