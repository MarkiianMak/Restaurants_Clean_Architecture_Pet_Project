
using Restaurants.Infrastucture.Extentions;
using Restaurants.Infrastucture.Seeders;
using Restaurants.Application.Extentions;
using Serilog;
using Serilog.Events;
using Restaurants.API.Middleware;
using Restaurants.Domain.Entities;
using Microsoft.OpenApi.Models;
using Restaurants.API.Extentions;

var builder = WebApplication.CreateBuilder(args);


builder.AddPresentation();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();



var app = builder.Build();

var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
await seeder.Seed();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TimeTrackingMiddleware>();


// Configure the HTTP request pipeline.
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}


app.UseHttpsRedirection();

app.MapGroup("api/identity")
    .WithTags("Identity")
    .MapIdentityApi<User>();


app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }