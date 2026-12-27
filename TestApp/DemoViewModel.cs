namespace TestApp
{
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class DemoViewModel : INotifyPropertyChanged
    {
        private string name = "World";
        private int ticks;

        private DemoProfile profile = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        public DemoProfile Profile
        {
            get => profile;
            set
            {
                if (profile != value)
                {
                    profile = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Ticks
        {
            get => ticks;
            set
            {
                if (ticks != value)
                {
                    ticks = value;
                    OnPropertyChanged();
                }
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new(propertyName));
    }
}
