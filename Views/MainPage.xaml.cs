using Microsoft.Extensions.DependencyInjection;
using ContactCommunityApp.ViewModels;

namespace ContactCommunityApp.Views;

public partial class MainPage : ContentPage
{
    public MainPage() : this(MauiProgram.Services.GetRequiredService<MainViewModel>()) { }

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}