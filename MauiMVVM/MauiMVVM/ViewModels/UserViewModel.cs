using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiMVVM.ViewModels
{
    public class UserViewModel : INotifyPropertyChanged
    {

        private string _userName;
        public string UserName
        {
            get { return _userName; }
            set { _userName = value.ToLower(); OnPropertyChanged(nameof(UserName)); }
        }

        private string _email;
        public string Email 
        {
            get { return _email; }

            set { _email = value.ToLower(); OnPropertyChanged(nameof(Email)); }
        }

        private string _displayName;

        public ICommand ShowNameCommand { get; }  

        public string DisplayName
        {
            get { return _displayName; }
            set { _displayName = value; OnPropertyChanged(nameof(DisplayName)); }
        }


        void OnShowName()
        {
            DisplayName = $"Merhaba ,{UserName},\nEmail:{Email}";
        }

        public UserViewModel()
        {
            ShowNameCommand = new Command(OnShowName);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
