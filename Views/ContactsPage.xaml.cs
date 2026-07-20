using ContactCommunityApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ContactCommunityApp.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage() : this(MauiProgram.Services.GetRequiredService<ContactsViewModel>()) { }

    public ContactsPage(ContactsViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}