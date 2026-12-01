using server.Models;

namespace server.Data;

public static class ContactsData
{
    public static IReadOnlyList<Contact> Items { get; } =
    [
        new Contact
        {
            StatusId = "Active",
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Phone = "050-1234567"
        },
        new Contact
        {
            StatusId = "Active",
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com",
            Phone = "050-2345678"
        },
        new Contact
        {
            StatusId = "Inactive",
            FirstName = "David",
            LastName = "Cohen",
            Email = "david.cohen@example.com",
            Phone = "050-3456789"
        },
        new Contact
        {
            StatusId = "Active",
            FirstName = "Sarah",
            LastName = "Levi",
            Email = "sarah.levi@example.com",
            Phone = "050-4567890"
        }
    ];
}
