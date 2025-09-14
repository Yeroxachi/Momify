using Momify.Cities.Grpc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpcClient<CitiesService.CitiesServiceClient>();
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();