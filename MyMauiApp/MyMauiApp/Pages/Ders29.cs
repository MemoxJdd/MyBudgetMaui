using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;
using FmgLib.MauiMarkup;
using Microsoft.Maui.Layouts;
namespace MyMauiApp.Pages;
public partial class Ders29 : TabbedPage, IFmgLibHotReload
{    public Ders29()
    {
        this.InitializeHotReload();
    }
    public void Build()
    { this
        .UnselectedTabColor(Blue)
        .SelectedTabColor(Red)
        .Children(
           new Ders4(),
           new Ders5(),
           new Ders6(),
           new Ders7(),
           new Ders8()
        );                    
    }
}
