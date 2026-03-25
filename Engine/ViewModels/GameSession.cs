using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Engine.Models;
using Engine.Factories;

namespace Engine.ViewModels
{
    public class GameSession : NotificationClass
    {
        private Location _currentLocation;
        public Player CurrentPlayer { get; set; }

        public Location CurrentLocation {
            get { return _currentLocation; }
            set
            {
                _currentLocation = value;
                OnPropertyChanged(nameof(CurrentLocation));
                OnPropertyChanged(nameof(HasNorthLocation));
                OnPropertyChanged(nameof(HasSouthLocation));
                OnPropertyChanged(nameof(HasEastLocation));
                OnPropertyChanged(nameof(HasWestLocation));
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
    }
}
