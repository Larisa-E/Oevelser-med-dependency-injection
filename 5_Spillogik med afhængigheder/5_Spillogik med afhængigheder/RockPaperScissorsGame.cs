using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Spillogik_med_afhængigheder
{
    // Both games implement the same interface, so they can be swapped easily
    public class RockPaperScissorsGame : IGameEngine
    {
        public void Play()
        {
            string[] options = { "rock", "paper", "scissors" };
            var random = new Random();
            Console.WriteLine("Choose: rock, paper, or scissors");
            string? userChoice = Console.ReadLine()?.ToLower();

            if (string.IsNullOrWhiteSpace(userChoice) || !options.Contains(userChoice))
            {
                Console.WriteLine("Invalid input. Please enter rock, paper, or scissors.");
                return;
            }

            string computerChoice = options[random.Next(options.Length)];
            Console.WriteLine($"Computer chose: {computerChoice}");

            if (userChoice == computerChoice)
                Console.WriteLine("It's a tie!");
            else if ((userChoice == "rock" && computerChoice == "scissors") ||
                     (userChoice == "paper" && computerChoice == "rock") ||
                     (userChoice == "scissors" && computerChoice == "paper"))
                Console.WriteLine("You win!");
            else
                Console.WriteLine("You lose!");
        }
    }
}
