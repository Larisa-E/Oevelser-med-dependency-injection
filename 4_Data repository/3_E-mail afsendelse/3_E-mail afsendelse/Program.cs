using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace _3_E_mail_afsendelse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // DI container
            var services = new ServiceCollection();

            // IEmailSender implementation
            services.AddSingleton<IEmailSender, ConsoleEmailSender>();

            // logging
            services.AddLogging(configure => configure.AddConsole());

            // NotificationService
            services.AddTransient<NotificationService>();

            // Build service provider
            var serviceProvider = services.BuildServiceProvider();

            // Resolve NotificationService and send test email
            var notificationService = serviceProvider.GetRequiredService<NotificationService>();
            notificationService.SendTestEmail();
        }
    }
}
