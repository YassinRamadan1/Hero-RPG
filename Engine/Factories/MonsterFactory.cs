using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine.Models;

namespace Engine.Factories
{
    public static class MonsterFactory
    {
        public static Monster CreateMonster(int monsterID)
        {
            Monster newMonster;
            switch(monsterID)
            {
                case 1:
                    newMonster = new Monster("Snake", "Snake.png", 4, 4, 1, 2, 5, 1);
                    AddLootItem(newMonster, 9001, 25);
                    AddLootItem(newMonster, 9002, 75);
                    break;
                case 2:
                    newMonster = new Monster("Rat", "Rat.png", 4, 4, 1, 2, 5, 1);
                    AddLootItem(newMonster, 9003, 25);
                    AddLootItem(newMonster, 9004, 75); 
                    break;
                case 3:
                    newMonster = new Monster("Spider", "GiantSpider.png", 4, 4, 1, 4, 5, 1);
                    AddLootItem(newMonster, 9005, 25);
                    AddLootItem(newMonster, 9006, 75);
                    break;
                default:
                    throw new ArgumentException(String.Format("MonsterType {0} doesn't exist", monsterID));
            }
            return newMonster;
        }

        private static void AddLootItem(Monster monster, int itemID, int percentage)
        {
            if (RandomNumberGenerator.WholeNumberBetween(1, 100) <= percentage)
            {
                monster.Loot.Add(new ItemQuantity(itemID, 1));
            }
        }
    }
}
