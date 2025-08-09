using System.ComponentModel;

namespace DemoMaui4
{
    public partial class MainPage : ContentPage ,INotifyPropertyChanged
    {
        private string _userName;
        public string UserName
        {
            get
            {
                return _userName;
            }
            set
            {
                _userName = value;
                OnPropertyChanged();
            }
        }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

        }

        
    }

}
