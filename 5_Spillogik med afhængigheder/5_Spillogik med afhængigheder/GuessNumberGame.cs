using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Spillogik_med_afhængigheder
{
    // Both games implement the same interface, so they can be swapped easily
    public class GuessNumberGame : IGameEngine
    {
        public void Play() 
        {
            var random = new Random();
            var number = random.Next(1, 10);
            int guess;
            Console.WriteLine("Guess the number between 1 and 10:");
            do
            {
                Console.WriteLine("Your guess: ");
                int.TryParse(Console.ReadLine(), out guess);
                if (guess < number)
                    Console.WriteLine("Too low");
                else if (guess > number)
                    Console.WriteLine("Too high!");
            } while (guess != number);
            Console.WriteLine("Correct!");
        }
    }
}
