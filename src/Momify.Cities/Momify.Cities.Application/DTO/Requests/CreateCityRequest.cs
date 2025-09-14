namespace Momify.Cities.Application.DTO.Requests;

public record CreateCityRequest
{
    public required string Name { get; init; }
}