using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine.Models;
using Engine.Factories;

namespace Engine.ViewModels
{
    public class GameSession
    {
        public Player CurrentPlayer { get; set; }

        public Location CurrentLocation { get; set; }

        public World CurrentWorld { get; set; }
        public GameSession()
        {
            CurrentPlayer = new Player();
            CurrentPlayer.Name = "Asta";
            CurrentPlayer.CharacterType = Player.PlayerClass.Normal;
            CurrentPlayer.HitPoints = 500;
            CurrentPlayer.ExperiencePoints = 100;
            CurrentPlayer.Level = 1;
            CurrentPlayer.Gold = 10000;
            WorldFactory worldFactory = new WorldFactory();
            CurrentWorld = worldFactory.CreateWorld();
            CurrentLocation = CurrentWorld.LocationAt(0, -1);
        }
    }
}
