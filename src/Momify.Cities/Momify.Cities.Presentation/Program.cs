using Momify.Cities.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc(opts =>
{
});
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapGrpcService<CityService>();
app.Run();
