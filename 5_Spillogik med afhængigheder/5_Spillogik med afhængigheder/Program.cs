using Microsoft.Extensions.DependencyInjection;

namespace _5_Spillogik_med_afhængigheder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // DI container
            var services = new ServiceCollection();

            // Extra: Choose game from config (could be from file/env, here hardcoded)
            string gameConfig = "GuessNumber"; // Change to "RockPaperScissors" to switch

            if (gameConfig == "GuessNumber")
                services.AddTransient<IGameEngine, GuessNumberGame>();
            else
                services.AddTransient<IGameEngine, RockPaperScissorsGame>();

            services.AddTransient<GameRunner>();

            var provider = services.BuildServiceProvider();

            // DI: GameRunner gets the correct game injected
            var runner = provider.GetRequiredService<GameRunner>();
            runner.Run();
        }
    }
}
