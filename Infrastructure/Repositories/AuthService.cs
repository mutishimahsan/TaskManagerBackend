using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Repositories
{
    public class AuthService(AppDbContext context, IConfiguration config) : IAuthService
    {
        private readonly AppDbContext _context = context;
        private readonly IConfiguration _config = config;

        public async Task<List<UserListDto>> GetTenantUsersAsync(int tenantId)
        {
            return await _context.Users
            .Where(u => u.TenantId == tenantId)
            .Include(u => u.Role)
            .Select(u => new UserListDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                RoleId = u.RoleId,
                RoleName = u.Role!.Name
            }).ToListAsync();
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, dto.Password)
                == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return await CreateTokenAsync(user);
        }

        public async Task<UserResponseDto?> RegisterAsync(RegisterDto dto)
        {
            var tenant = await _context.Tenants.FindAsync(dto.TenantId);
            if (tenant == null) 
                throw new Exception("Tenant not found");

            if (await _context.Users.AnyAsync(u => u.Email == dto.Email && u.TenantId == dto.TenantId))
                return null;

            var user = new User();
            
            var hashedPassword = new PasswordHasher<User>()
                .HashPassword(user, dto.Password);

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.PasswordHash = hashedPassword;
            //user.Role = "User";
            user.TenantId = dto.TenantId;
            var defaultRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == "User" && r.TenantId == dto.TenantId);

            if (defaultRole == null)
                throw new Exception("Default 'User' role not found for this tenant");

            user.RoleId = defaultRole.Id;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserResponseDto
            {
                Username = user.Username,
                Email = user.Email,
                Token = await CreateTokenAsync(user)
            };
        }

        public async Task UpdateUserRoleAsync(UpdateUserRoleDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) throw new Exception("User not found");

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == dto.NewRole && r.TenantId == user.TenantId);
            if (role == null) throw new Exception("Role not found for this tenant");

            user.RoleId = role.Id;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            Console.WriteLine($"Searching for user with email: {dto.Email}");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.Trim().ToLower());

            if (user == null)
            {
                Console.WriteLine($"User not found for email: {dto.Email}");
                return false;
            }

            var token = Guid.NewGuid().ToString();

            user.ResetToken = token;
            user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);

            await _context.SaveChangesAsync();

            // TODO: Send token via email service
            Console.WriteLine($"Password reset token for {user.Email}: {token}");
            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == dto.Email.ToLower() &&
                u.ResetToken == dto.Token &&
                u.ResetTokenExpiry > DateTime.UtcNow);

            if (user == null) return false;

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, dto.NewPassword);

            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            await _context.SaveChangesAsync();
            return true;
        }


        private async Task<string> CreateTokenAsync(User user)
        {
            var role = await _context.Roles.FindAsync(user.RoleId);
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("username", user.Username),
            // Standard claim for .NET authorization
            new Claim(ClaimTypes.Role, role?.Name ?? "User"), 
            // Simple claim for frontend
            new Claim("role", role?.Name ?? "User"),
            new Claim("tenantId", user.TenantId.ToString())
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
