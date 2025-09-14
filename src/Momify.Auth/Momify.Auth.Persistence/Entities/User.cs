using Momify.Auth.Persistence.Enums;

namespace Momify.Auth.Persistence.Entities;

public class User : BaseEntity
{
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PasswordHash { get; set; }
    public Guid? CityId { get; set; }
    public required UserRole UserRole { get; set; }
}