using Restaurants.API.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Restaurants.API.Controllers.Tests;

public class RestaurantsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _webApplicationFactory;

    public RestaurantsControllerTests(WebApplicationFactory<Program> webApplicationFactory)
    {
        _webApplicationFactory = webApplicationFactory;
    }

    [Fact()]
    public async Task GetAll_ForValidRequest_ShouldReturn200Ok()
    {
        var client = _webApplicationFactory.CreateClient();

        var result = await client.GetAsync("/api/restaurants");

        result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [Fact()]
    public async Task GetRestaurantById_ForNonExistingId_ShouldReturn404NotFound()
    {
        var client = _webApplicationFactory.CreateClient();
         
        var result = await client.GetAsync("/api/restaurants/9999");

        result.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);

    }
}