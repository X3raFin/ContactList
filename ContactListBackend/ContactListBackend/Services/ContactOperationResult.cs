using ContactListBackend.Enums;
using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    public record ContactOperationResult(ContactOperationStatus Status, ContactDetailsDto? Contact = null);
}
