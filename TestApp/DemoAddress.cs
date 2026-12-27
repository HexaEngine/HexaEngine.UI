namespace TestApp
{
    using System.ComponentModel;

    public class DemoAddress : INotifyPropertyChanged
    {
        private string city = "Berlin";

        public event PropertyChangedEventHandler? PropertyChanged;

        public string City
        {
            get => city;
            set
            {
                if (city != value)
                {
                    city = value;
                    PropertyChanged?.Invoke(this, new(nameof(City)));
                }
            }
        }
    }
}
