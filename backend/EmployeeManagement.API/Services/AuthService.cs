using EmployeeManagement.API.Configuration;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services
{
    public class AuthService :IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _hasher;
        private readonly JwtSettings _jwtSettings;
        public AuthService(ApplicationDbContext context, IPasswordHasher<User> hasher, IOptions<JwtSettings> jwtOptions)
        {
            _context = context;
            _hasher = hasher;
            _jwtSettings = jwtOptions.Value;
        }
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            // 1. Check whether email already exists
            string email = dto.Email.Trim();

            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            // 2. Create user object
            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // 3. Hash password
            user.PasswordHash = _hasher.HashPassword(
                user, dto.Password);

            // 4. Save user in database
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            // 5. Generate JWT token
            return GenerateAuthResponse(user);
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            // 1. Find user by email
            string email = dto.Email.Trim();

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email.ToLower() == email.ToLower());

            // 2. Check whether user exists
            if (user == null)
            {
                return null;
            }

            // 3. Check whether account is active
            if (!user.IsActive)
            {
                return null;
            }

            // 4. Verify password
            var passwordResult = _hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (passwordResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _hasher.HashPassword(
                    user, dto.Password);

                await _context.SaveChangesAsync();
            }

            // 5. Generate JWT token
            return GenerateAuthResponse(user);
        }

        private AuthResponseDto GenerateAuthResponse(User user)
        {
            // 1. Define user claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };
            if (user.EmployeeId.HasValue)
            {
                claims.Add(new Claim(
                    "EmployeeId",
                    user.EmployeeId.Value.ToString()
                ));
            }

            // 2. Create signing key
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.Key));

            // 3. Create signing credentials
            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            // 4. Calculate token expiration
            var expiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpiryMinutes);

            // 5. Create JWT token
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            // 6. Convert token into string
            string tokenString = new JwtSecurityTokenHandler()
                .WriteToken(token);

            // 7. Return authentication response
            return new AuthResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = tokenString,
                ExpiresAt = expiresAt
            };
        }
        
    }
}
