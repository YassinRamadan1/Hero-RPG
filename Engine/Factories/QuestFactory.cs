using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine.Models;

namespace Engine.Factories
{
    public static class QuestFactory
    {
        private static List<Quest> _quests = new List<Quest>();
        static QuestFactory()
        {
            List<ItemQuantity> itemsToComplete = new List<ItemQuantity>();
            List<ItemQuantity> rewardItems = new List<ItemQuantity>();

            itemsToComplete.Add(new ItemQuantity(9001, 5));
            rewardItems.Add(new ItemQuantity(1002, 1));

            _quests.Add(new Quest(1, "Clear the herb garden", "Defeat the snakes in the Herbalist's garden",
                                  itemsToComplete, 25, 10, rewardItems));
        }

        public static Quest GetQuestByID(int id)
        {
            foreach (Quest quest in _quests)
            {
                if(quest.QuestID == id)
                    return quest;
            }
            return null;
        }
    }
}
