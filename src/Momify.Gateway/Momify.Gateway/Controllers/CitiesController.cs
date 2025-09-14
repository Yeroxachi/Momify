using Microsoft.AspNetCore.Mvc;
using Momify.Cities.Grpc;

namespace Momify.Gateway.Controllers;


public class CitiesController(CitiesService.CitiesServiceClient client) : BaseController
{
    public async Task<ActionResult> GetCities()
    {
        var s = await client.GetCitiesAsync();
    }
}