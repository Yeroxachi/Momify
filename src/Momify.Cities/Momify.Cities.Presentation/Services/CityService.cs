using Grpc.Core;
using Momify.Cities.Grpc;
using Momify.Cities.Mappers;

namespace Momify.Cities.Services;

public class CityService : CitiesService.CitiesServiceBase
{
    public override Task<GetCitiesResponse> GetCities(GetCitiesRequest request, ServerCallContext context)
    {
        
        return base.GetCities(request, context);
    }

    public override Task<GetCityByIdResponse> GetCityById(GetCityByIdRequest request, ServerCallContext context)
    {
        return base.GetCityById(request, context);
    }

    public override Task<CreateCityResponse> CreateCity(CreateCityRequest request, ServerCallContext context)
    {
        var req = request.MapTo();
        context.Status = Status.DefaultCancelled;
        
        return base.CreateCity(request, context);
    }

    public override Task<UpdateCityResponse> UpdateCity(UpdateCityRequest request, ServerCallContext context)
    {
        return base.UpdateCity(request, context);
    }

    public override Task<DeleteCityResponse> DeleteCity(DeleteCityRequest request, ServerCallContext context)
    {
        return base.DeleteCity(request, context);
    }
}