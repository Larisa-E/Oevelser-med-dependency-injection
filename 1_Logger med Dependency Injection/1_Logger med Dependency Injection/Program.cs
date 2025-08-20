using Microsoft.Extensions.DependencyInjection;
using System;

namespace _1_Logger_med_Dependency_Injection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Hardcoded dependency
            var userService1 = new UserService(new ConsoleLogger());
            userService1.CreateUser("Alice");

            var userService2 = new UserService(new FileLogger());
            userService2.CreateUser("Bob");

            // Using DI container
            var services = new ServiceCollection();
            services.AddTransient<ILogger, ConsoleLogger>();
            services.AddTransient<UserService>();

            var provider = services.BuildServiceProvider();
            var userServiceFromDi = provider.GetRequiredService<UserService>();
            userServiceFromDi.CreateUser("Charlie");

            Console.WriteLine("Done. Check log.txt for file output.");
        }
    }
}
