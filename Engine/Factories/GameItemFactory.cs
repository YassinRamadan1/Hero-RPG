using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine.Models;

namespace Engine.Factories
{
    public static class GameItemFactory
    {
        private static List<GameItem> _standardGameItems;
        static GameItemFactory()
        {
            _standardGameItems = new List<GameItem>();
            _standardGameItems.Add(new Weapon(1001, "Pointy Stick", 1, 1, 2));
            _standardGameItems.Add(new Weapon(1002, "Rusty Sword", 5, 1, 3));
        }
        public static GameItem CreateGameItem(int itemTypeID)
        {
            foreach (GameItem gameItem in _standardGameItems)
            {
                if (gameItem.ItemTypeID == itemTypeID)
                {
                    return gameItem.Clone();
                }
            }
            return null;
        }
    }
}
