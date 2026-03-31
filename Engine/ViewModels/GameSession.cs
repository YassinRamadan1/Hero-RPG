using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Engine.Models;
using Engine.Factories;
using Engine.EventArgs;

namespace Engine.ViewModels
{
    public class GameSession : NotificationClass
    {
        public EventHandler<GameMessageEventArgs> OnMessageRaised;

        private Location _currentLocation;
        private Monster _currentMonster;
        public Player CurrentPlayer { get; set; }
        public Weapon CurrentWeapon { get; set; }
        public Location CurrentLocation {
            get { return _currentLocation; }
            set
            {
                _currentLocation = value;
                LoadLocationQuests();
                LoadLocationMonster();
                OnPropertyChanged(nameof(CurrentLocation));
                OnPropertyChanged(nameof(HasNorthLocation));
                OnPropertyChanged(nameof(HasSouthLocation));
                OnPropertyChanged(nameof(HasEastLocation));
                OnPropertyChanged(nameof(HasWestLocation));
            }
        }
        public Monster CurrentMonster
        {
            get { return _currentMonster; }
            set
            {
                _currentMonster = value;
                if(CurrentMonster != null)
                {
                    RaiseMessage("");
                    RaiseMessage(String.Format("You see a {0} here!", CurrentMonster.Name));
                }    
                OnPropertyChanged(nameof(CurrentMonster));
                OnPropertyChanged(nameof(HasMonster));
            }
        }
        public bool HasMonster
        {
            get
            {
                return _currentMonster != null;
            }
        }

        public bool HasNorthLocation { 
            get
            {
                return CurrentWorld.LocationAt(_currentLocation.XCoordinate, _currentLocation.YCoordinate + 1) != null;
            } 
        }

        public bool HasSouthLocation
        {
            get
            {
                return CurrentWorld.LocationAt(_currentLocation.XCoordinate, _currentLocation.YCoordinate - 1) != null;
            }
        }

        public bool HasEastLocation
        {
            get
            {
                return CurrentWorld.LocationAt(_currentLocation.XCoordinate + 1, _currentLocation.YCoordinate) != null;
            }
        }

        public bool HasWestLocation
        {
            get
            {
                return CurrentWorld.LocationAt(_currentLocation.XCoordinate - 1, _currentLocation.YCoordinate) != null;
            }
        }

        public World CurrentWorld { get; set; }
        public GameSession()
        {
            CurrentPlayer = new Player
            {
                Name = "Asta",
                CharacterType = Player.PlayerClass.Normal,
                HitPoints = 500,
                ExperiencePoints = 100,
                Level = 1,
                Gold = 10000
            };

            if (!CurrentPlayer.Weapons.Any())
            {
                CurrentPlayer.AddItemToInventory(GameItemFactory.CreateGameItem(1001));
            }

            CurrentWorld = WorldFactory.CreateWorld();
            CurrentLocation = CurrentWorld.LocationAt(0, -1);
        }
        public void MoveNorth()
        {
            if (HasNorthLocation)
            {
                CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate, CurrentLocation.YCoordinate + 1);
            }
        }
        public void MoveSouth()
        {
            if (HasSouthLocation)
            {
                CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate, CurrentLocation.YCoordinate - 1);
            }
        }
        public void MoveEast()
        {
            if (HasEastLocation)
            {
                CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate + 1, CurrentLocation.YCoordinate);
            }
        }
        public void MoveWest()
        {
            if (HasWestLocation)
            { 
                CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate - 1, CurrentLocation.YCoordinate);
            }
        }
        private void LoadLocationQuests()
        {
            foreach (Quest locationQuest in CurrentLocation.Quests)
            {
                bool playerHasQuest = false;
                foreach (QuestStatus playerQuest in CurrentPlayer.Quests)
                {
                    if (locationQuest.QuestID == playerQuest.Quest.QuestID)
                    {
                        playerHasQuest = true;
                        break;
                    }
                }
                if(!playerHasQuest)
                {
                    CurrentPlayer.Quests.Add(new QuestStatus(locationQuest));
                }
            }
        }
        private void LoadLocationMonster()
        {
            CurrentMonster = CurrentLocation.GetMonster();
        }
        public void AttackMonster()
        {
            if (CurrentMonster == null)
                return;
            if (CurrentWeapon == null)
            {
                RaiseMessage("You must pick a weapon, to attack.");
                return;
            }
            int damageToMonster = RandomNumberGenerator.WholeNumberBetween(CurrentWeapon.MinimumDamage, CurrentWeapon.MaximumDamage);
            
            if(damageToMonster == 0)
            {
                RaiseMessage($"You missed the {CurrentMonster.Name}.");
            }
            else
            {
                CurrentMonster.HitPoints -= damageToMonster;
                RaiseMessage($"You hit the {CurrentMonster.Name} for {damageToMonster} points.");
            }

            if(CurrentMonster.HitPoints <= 0)
            {
                RaiseMessage("");
                RaiseMessage($"You defeated the {CurrentMonster.Name}!");
                CurrentPlayer.Gold += CurrentMonster.RewardGold;
                RaiseMessage($"You receive {CurrentMonster.RewardGold} gold.");
                CurrentPlayer.ExperiencePoints += CurrentMonster.RewardExperiencePoints;
                RaiseMessage($"You receive {CurrentMonster.RewardExperiencePoints} experience points.");
                foreach(ItemQuantity item in CurrentMonster.Loot)
                {
                    GameItem rewardItem = GameItemFactory.CreateGameItem(item.ItemID);
                    for (int i = 0; i < item.Quantity; i++)
                    {
                        CurrentPlayer.AddItemToInventory(rewardItem);
                    }
                    RaiseMessage($"You receive {item.Quantity} {rewardItem.Name}.");
                }
                LoadLocationMonster();
            }
            else
            {
                int damageToPlayer = RandomNumberGenerator.WholeNumberBetween(CurrentMonster.MinimumDamage, CurrentMonster.MaximumDamage);

                if (damageToPlayer == 0)
                {
                    RaiseMessage("The monster attacks, but misses you.");
                }
                else
                {
                    CurrentPlayer.HitPoints -= damageToPlayer;
                    RaiseMessage($"The {CurrentMonster.Name} hit you for {damageToPlayer} points.");

                    if (CurrentPlayer.HitPoints <= 0)
                    {
                        RaiseMessage("");
                        RaiseMessage($"The {CurrentMonster.Name} killed you.");
                        CurrentLocation = CurrentWorld.LocationAt(0, -1);
                        CurrentPlayer.HitPoints = CurrentPlayer.Level * 10;
                    }
                }
            }
        }
        public void RaiseMessage(string message)
        {
            OnMessageRaised?.Invoke(this, new GameMessageEventArgs(message));
        }
    }
}
