using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_Logger_med_Dependency_Injection
{
    public class UserService
    {

        // Dependencies (services or resources) are provided from the outside (ILogger), not hardcoded
        private readonly ILogger _logger;

        public UserService(ILogger logger)
        {
            _logger = logger;
        }

        public void CreateUser(string username)
        {
            // Simulate user creation
            _logger.Log($"User '{username}' created.");
        }
    }
}
