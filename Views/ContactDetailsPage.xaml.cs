using ContactCommunityApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ContactCommunityApp.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage() : this(MauiProgram.Services.GetRequiredService<ContactDetailsViewModel>()) { }

    public ContactDetailsPage(ContactDetailsViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}