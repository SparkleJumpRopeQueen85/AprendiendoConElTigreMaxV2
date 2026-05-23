using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Security.Cryptography;
using System.Text;

namespace AppTigreMaxV2.Services
{
    public class AuthService
    {
        private readonly DataContext _context;
        private const string Salt = "TigreMaxSalt2025";

        public AuthService(DataContext context)
        {
            _context = context;
        }

        public async Task<UserModel?> LoginAsync(string email, string password)
        {
            var hash = HashPassword(password);
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == hash && u.IsActive);
        }

        public async Task<(UserModel? User, string Error)> RegisterAsync(
            string fullName, string email, string phone, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Email == email))
                return (null, "El correo ya está registrado");

            var user = new UserModel
            {
                FullName = fullName,
                Email = email,
                Phone = phone,
                PasswordHash = HashPassword(password),
                IsTutor = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return (user, string.Empty);
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + Salt));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}