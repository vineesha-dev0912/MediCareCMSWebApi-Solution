using MediCareCMSWebApi.Models;
using MediCareCMSWebApi.Repository;

namespace MediCareCMSWebApi.Service
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly ILogger<LoginService> _logger;

        public LoginService(ILoginRepository loginRepository, ILogger<LoginService> logger)
        {
            _loginRepository = loginRepository;
            _logger = logger;
        }

        public User? AuthenticateUser(string username, string password)
        {
            var user = _loginRepository.ValidateUser(username, password);

            if (user == null)
            {
                _logger.LogWarning("Authentication failed for user {Username}", username);
                return null;
            }

            _logger.LogInformation("User {Username} successfully authenticated.", username);
            return user;
        }
    }
}
