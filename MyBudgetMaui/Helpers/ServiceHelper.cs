using Microsoft.Maui;

namespace MyBudgetMaui.Helpers;

public static class ServiceHelper
{
    public static T GetService<T>() where T : notnull =>
        CurrentServices.GetService<T>() ?? throw new InvalidOperationException($"Service {typeof(T)} not found!");

    private static IServiceProvider CurrentServices =>
        Application.Current?.Handler?.MauiContext?.Services
        ?? throw new InvalidOperationException("Maui services not ready yet.");
}
