using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Engine.Models
{
    public class Player
    {
        public enum PlayerClass : byte
        {
            normal
        }
        public string Name { get; set; }
        public PlayerClass CharacterType { get; set; }
        public int ExperiencePoints { get; set; }
        public int HitPoints { get; set; }
        public int Level { get; set; }
        public int Gold { get; set; }
    }
}
