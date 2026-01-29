using Microsoft.EntityFrameworkCore;
using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Services
{
    public interface IAuthenticationService
    {
        Task<User?> LoginAsync(string username, string password);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<User?> GetCurrentUserAsync();
        Task LogoutAsync();
        Task<bool> IsUserLockedAsync(string username);
        Task ResetFailedAttemptsAsync(string username);
        Task LogAuditAsync(int userId, string action, string tableName, int? recordId = null, string? description = null);
    }

    public class AuthenticationService : IAuthenticationService
    {
        private readonly InventoryDbContext _context;
        private User? _currentUser;

        public AuthenticationService(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

                if (user == null)
                {
                    await LogAuditAsync(0, "Login", "Users", null, $"Failed login attempt for username: {username} (User not found)");
                    return null;
                }

                // Check if account is locked
                if (user.IsAccountLocked)
                {
                    await LogAuditAsync(user.Id, "Login", "Users", user.Id, $"Login attempt for locked account: {username}");
                    return null;
                }

                // Verify password using BCrypt
                if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    // Increment failed attempts
                    user.IncrementFailedAttempts();
                    await _context.SaveChangesAsync();

                    await LogAuditAsync(user.Id, "Login", "Users", user.Id, $"Failed login attempt for username: {username} (Invalid password)");
                    return null;
                }

                // Successful login
                user.ResetFailedAttempts();
                user.LastLoginDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _currentUser = user;

                await LogAuditAsync(user.Id, "Login", "Users", user.Id, $"Successful login for username: {username}");
                return user;
            }
            catch (Exception ex)
            {
                await LogAuditAsync(0, "Login", "Users", null, $"Login error for username: {username} - {ex.Message}");
                return null;
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                // Verify current password using BCrypt
                if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                    return false;

                // Set new password with BCrypt hashing
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                await LogAuditAsync(userId, "Update", "Users", userId, "Password changed");
                return true;
            }
            catch (Exception ex)
            {
                await LogAuditAsync(userId, "Update", "Users", userId, $"Password change error: {ex.Message}");
                return false;
            }
        }

        public async Task<User?> GetCurrentUserAsync()
        {
            if (_currentUser != null)
            {
                // Refresh user data from database
                _currentUser = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == _currentUser.Id);
            }
            return _currentUser;
        }

        public async Task LogoutAsync()
        {
            if (_currentUser != null)
            {
                await LogAuditAsync(_currentUser.Id, "Logout", "Users", _currentUser.Id, $"User logged out: {_currentUser.Username}");
                _currentUser = null;
            }
        }

        public async Task<bool> IsUserLockedAsync(string username)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            return user?.IsAccountLocked ?? false;
        }

        public async Task ResetFailedAttemptsAsync(string username)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user != null)
            {
                user.ResetFailedAttempts();
                await _context.SaveChangesAsync();
            }
        }

        public async Task LogAuditAsync(int userId, string action, string tableName, int? recordId = null, string? description = null)
        {
            try
            {
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Action = action,
                    TableName = tableName,
                    RecordId = recordId,
                    Description = description,
                    IpAddress = "127.0.0.1", // In a real app, get from HttpContext
                    UserAgent = "Desktop Application",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Don't throw exceptions from audit logging
            }
        }
    }
}