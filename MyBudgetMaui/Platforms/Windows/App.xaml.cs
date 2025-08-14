/*using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MyBudgetMaui.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}*/
using Microsoft.UI.Xaml;

namespace MyBudgetMaui.WinUI;

public partial class App : MauiWinUIApplication
{
    public App()
    {
        this.InitializeComponent();

#if DEBUG
        // WinUI (Windows) yakalanmayan hataları kırmadan logla
        this.UnhandledException += (sender, e) =>
        {
            System.Diagnostics.Debug.WriteLine("WINUI Unhandled: " + e.Exception);
            e.Handled = true;   // 🔴 Debugger.Break yerine devam etsin
        };
#endif
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}

