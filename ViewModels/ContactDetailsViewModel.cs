using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactCommunityApp.Services;
using System.Threading.Tasks;

namespace ContactCommunityApp.ViewModels;

[QueryProperty(nameof(Contact), "Contact")]
public partial class ContactDetailsViewModel : ObservableObject
{
    private readonly ContactService contactService;

    [ObservableProperty]
    private Contact contact = new();

    [ObservableProperty]
    private bool isEditing;

    public ContactDetailsViewModel(ContactService contactService)
    {
        this.contactService = contactService;
    }

    [RelayCommand]
    private void Edit()
    {
        IsEditing = true;
    }

    [RelayCommand]
    private void Save()
    {
        contactService.UpdateContact(Contact);
        IsEditing = false;
    }

    [RelayCommand]
    private async Task Back()
    {
        await Shell.Current.GoToAsync("..");
    }
}