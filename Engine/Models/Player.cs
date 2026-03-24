using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Engine.Models
{
    public class Player : INotifyPropertyChanged
    {
        public enum PlayerClass : byte
        {
            Normal
        }

        private string _name;
        private PlayerClass _characterType;
        private int _level;
        private int _hitPoints;
        private int _experiencePoints;
        private int _gold;
        public string Name
        { 
            get { return _name; }
            set {
                _name = value;
                OnPropertyChanged("Name");
            } 
        }
        public PlayerClass CharacterType
        {
            get { return _characterType; }
            set
            {
                _characterType = value;
                OnPropertyChanged("CharacterType");
            }
        }
        public int ExperiencePoints
        {
            get { return _experiencePoints; }
            set
            {
                _experiencePoints = value;
                OnPropertyChanged("ExperiencePoints");
            }
        }
        public int HitPoints
        {
            get { return _hitPoints; }
            set
            {
                _hitPoints = value;
                OnPropertyChanged("HitPoints");
            }
        }
        public int Level
        {
            get { return _level; }
            set
            {
                _level = value;
                OnPropertyChanged("Level");
            }
        }
        public int Gold
        {
            get { return _gold; }
            set
            {
                _gold = value;
                OnPropertyChanged("Gold");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void  OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
