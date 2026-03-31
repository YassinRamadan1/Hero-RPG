using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Engine.Models
{
    public class World
    {
        private List<Location> _locations = new List<Location>();

        public void AddLocation(int xCoordinate, int yCoordinate, string name, string description, string imageName)
        {
            Location newLocation = new Location();
            newLocation = new Location();
            newLocation.XCoordinate = xCoordinate;
            newLocation.YCoordinate = yCoordinate;
            newLocation.Name = name;
            newLocation.Description = description;
            newLocation.ImageName = String.Format("pack://application:,,,/Engine;component/Images/Locations/{0}", imageName);
            _locations.Add(newLocation);
        }

        public Location LocationAt(int xCoordinate, int yCoordinate)
        {
            foreach (Location loc in _locations)
                if (loc.XCoordinate == xCoordinate && loc.YCoordinate == yCoordinate)
                    return loc;
            return null;
        }
    }
}
