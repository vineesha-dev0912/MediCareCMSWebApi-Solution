using MediCareCMSWebApi.Models;
using MediCareCMSWebApi.Service;
using Microsoft.EntityFrameworkCore;

namespace MediCareCMSWebApi.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly MediCareDbContext _context;
        private readonly ILogger<LoginRepository> _logger;

        public LoginRepository(MediCareDbContext context, ILogger<LoginRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public User? ValidateUser(string username, string password)
        {
            var dbUser = _context.Users.FirstOrDefault(u => u.Username == username);
            if (dbUser == null || !PasswordHelper.Verify(password, dbUser.Password))
                return null;

            // Legacy plain-text password: upgrade it to a hash now that we know it is correct.
            if (!PasswordHelper.IsHashed(dbUser.Password))
            {
                try
                {
                    var hash = PasswordHelper.Hash(password);
                    _context.Users.Where(u => u.UserId == dbUser.UserId)
                        .ExecuteUpdate(s => s.SetProperty(u => u.Password, hash));
                }
                catch (Exception ex)
                {
                    // e.g. the Password column is too short for a hash: the login still works.
                    _logger.LogWarning(ex, "Could not upgrade the password hash for user {UserId}", dbUser.UserId);
                }
            }
            return dbUser;
        }
    }
}
