using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MyBudgetMaui.Data;
using MyBudgetMaui.Pages;
using Microsoft.Maui.Controls;
using System.Runtime.ExceptionServices; // FirstChanceException arg tipi için
using System.Diagnostics;
namespace MyBudgetMaui // App.xaml'daki x:Class ile birebir aynı olmalı
{
   
    public partial class App : Application
    {
        public App(IServiceProvider sp) // IServiceProvider ile alın
        {
            InitializeComponent();

#if DEBUG
            AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
                Debug.WriteLine("FirstChance: " + e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                Debug.WriteLine("Unhandled: " + e.ExceptionObject);
            TaskScheduler.UnobservedTaskException += (s, e) =>
                Debug.WriteLine("UnobservedTask: " + e.Exception);
#endif

            // var startPage = sp.GetRequiredService<SqlServerConnectionTestPage>(); // kayıtlı olduğuna emin
            MainPage = new NavigationPage(new MyBudgetMaui.Pages.AnaMenuPage());
        }
    }
}
