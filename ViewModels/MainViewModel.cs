using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactCommunityApp.Services;
using System.Xml.Linq;
using System.Threading.Tasks;   
using ContactCommunityApp.Views;

namespace ContactCommunityApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ContactService contactService;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phoneNumber = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    public MainViewModel(ContactService contactService)
    {
        this.contactService = contactService;
    }

    [RelayCommand]
    private async Task SaveContact()
    {
        if (string.IsNullOrWhiteSpace(Name))
            return;

        Contact contact = new()
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        };

        contactService.AddContact(contact);

        Name = string.Empty;
        Email = string.Empty;
        PhoneNumber = string.Empty;
        Description = string.Empty;

        await Shell.Current.GoToAsync("//" + nameof(ContactsPage));
    }
}