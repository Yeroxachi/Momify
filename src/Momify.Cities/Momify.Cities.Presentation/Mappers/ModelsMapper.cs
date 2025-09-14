using Momify.Cities.Application.DTO.Requests;
using Riok.Mapperly.Abstractions;

namespace Momify.Cities.Mappers;

[Mapper]
public static partial class ModelsMapper
{
    public static partial CreateCityRequest MapTo(this Grpc.CreateCityRequest req);
}