namespace Momify.Auth.Persistence.Entities;

public class RefreshToken : BaseEntity
{
    public required Guid UserId { get; init; }
    public User? User { get; init; }
    public required string Token { get; init; }
}