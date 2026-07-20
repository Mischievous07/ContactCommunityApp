using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactCommunityApp.Services;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using ContactCommunityApp.Views; 

namespace ContactCommunityApp.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    private readonly ContactService contactService;

    public ObservableCollection<Contact> Contacts => contactService.Contacts;

    [ObservableProperty]
    private Contact? selectedContact;

    public ContactsViewModel(ContactService contactService)
    {
        this.contactService = contactService;
    }

    partial void OnSelectedContactChanged(Contact? value)
    {
        if (value != null)
        {
            OpenDetailsCommand.Execute(value);
            SelectedContact = null;
        }
    }

    [RelayCommand]
    private async Task OpenDetails(Contact contact)
    {
        await Shell.Current.GoToAsync(
            nameof(ContactDetailsPage),
            new Dictionary<string, object> { { "Contact", contact } });
    }

    [RelayCommand]
    private async Task AddContact()
    {
        await Shell.Current.GoToAsync("//" + nameof(MainPage));
    }
}