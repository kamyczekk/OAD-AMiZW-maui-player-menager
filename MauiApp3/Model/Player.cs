using System.ComponentModel;

namespace MauiApp3.Model
{
    public class Player : INotifyPropertyChanged
    {
        private string _name = "";
        private int _level;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Id { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (_name == value)
                {
                    return;
                }

                _name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }

        public int Level
        {
            get => _level;
            set
            {
                if (_level == value)
                {
                    return;
                }

                _level = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Level)));
            }
        }
    }
}