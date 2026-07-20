using System.Collections.ObjectModel;
using ContactCommunityApp.Models;

namespace ContactCommunityApp.Services;

public class ContactService
{
    public ObservableCollection<Contact> Contacts { get; } = new();

    public void AddContact(Contact contact)
    {
        Contacts.Add(contact);
    }

    public void UpdateContact(Contact updatedContact)
    {
        var existingContact = Contacts.FirstOrDefault(c => c == updatedContact);

        if (existingContact != null)
        {
            var index = Contacts.IndexOf(existingContact);
            Contacts[index] = updatedContact;
        }
    }
}