using ContactCommunityApp.Services;
using ContactCommunityApp.ViewModels;
using ContactCommunityApp.Views;
using CommunityToolkit.Maui;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace ContactCommunityApp;

public static class MauiProgram
{
    public static IServiceProvider Services { get; private set; } = null!;

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ContactService>();

        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<ContactsViewModel>();
        builder.Services.AddTransient<ContactDetailsViewModel>();

        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ContactsPage>();
        builder.Services.AddTransient<ContactDetailsPage>();

        var app = builder.Build();
        Services = app.Services; 
        return app;
    }
}