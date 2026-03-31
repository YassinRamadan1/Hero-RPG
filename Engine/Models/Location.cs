using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine.Factories;

namespace Engine.Models
{
    public class Location
    {
        public int XCoordinate { get; set; }

        public int YCoordinate { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ImageName { get; set; }

        public List<Quest> Quests { get; set; } = new List<Quest>();

        public List<MonsterEncounter> MonsterHere { get; set; } = new List<MonsterEncounter>();

        public void AddMonster(int monsterID, int chanceOfEncounter)
        {
            foreach (MonsterEncounter monsterEncounter in MonsterHere)
            {
                if(monsterEncounter.MonsterID == monsterID)
                {
                    monsterEncounter.ChanceOfEncounter = chanceOfEncounter;
                    return;
                }
            }
            MonsterHere.Add(new MonsterEncounter(monsterID, chanceOfEncounter));
        }

        public Monster GetMonster()
        {
            if (!MonsterHere.Any())
            {
                return null;
            }

            int totalChance = 0;
            foreach (MonsterEncounter monsterEncounter in MonsterHere)
            {
                totalChance += monsterEncounter.ChanceOfEncounter;
            }
            int randomNumber = RandomNumberGenerator.WholeNumberBetween(1, totalChance);
            int accumulatedChance = 1;
            foreach(MonsterEncounter monsterEncounter in MonsterHere)
            {
                if (randomNumber < accumulatedChance + monsterEncounter.ChanceOfEncounter)
                {
                    return MonsterFactory.CreateMonster(monsterEncounter.MonsterID);
                }
                accumulatedChance += monsterEncounter.ChanceOfEncounter;
            }

            return MonsterFactory.CreateMonster(MonsterHere.Last().MonsterID);
        }
    }
}
