using Microsoft.EntityFrameworkCore;
using PersonalDiary.Data;
using System.Text.RegularExpressions;

namespace PersonalDiary.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly PasswordHasherService _passwordHasher;

        public AuthService(AppDbContext db, PasswordHasherService passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            username = username.Trim();

            if (!IsValidUsername(username) || !IsValidPassword(password))
                return false;

            if (await _db.Users.AnyAsync(user => user.Username == username))
                return false;

            var user = new User
            {
                Username = username,
                PasswordHash = _passwordHasher.HashPassword(password),
                CreatedAt = DateTime.UtcNow,
                EncryptionKey = EncryptionService.GenerateKey(),
                EncryptionIV = EncryptionService.GenerateIV()
            };

            _db.Users.Add(user);

            try
            {
                await _db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                // The unique index is the final authority when two registrations race.
                return false;
            }
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username.Trim());
            return user != null && _passwordHasher.VerifyPassword(password, user.PasswordHash)
                ? user
                : null;
        }

        private static bool IsValidUsername(string username) =>
            username.Length is >= 3 and <= 20 && Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");

        private static bool IsValidPassword(string password) =>
            !string.IsNullOrEmpty(password) &&
            password.Length >= 8 &&
            Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).+$");
    }
}
