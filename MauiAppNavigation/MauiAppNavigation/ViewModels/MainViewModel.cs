using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

using MauiAppNavigation.Page;

namespace MauiAppNavigation.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly INavigation _navigation;

        public ICommand NavigateToDetailCommand {  get; }

        public MainViewModel(INavigation navigation)
        {
            _navigation = navigation;
            NavigateToDetailCommand = new Command(async() =>
            {
                await _navigation.PushAsync(new DetailPage());
            });
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
