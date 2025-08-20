using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Spillogik_med_afhængigheder
{
    // GameRunner depends on IGameEngine, not a specific game.
    public class GameRunner
    {
        private readonly IGameEngine _gameEngine;

        // DI: Injects the game engine via constructor.
        public GameRunner(IGameEngine gameEngine)
        {
            _gameEngine = gameEngine;
        }

        public void Run()
        {
            _gameEngine.Play();
        }
    }
}
