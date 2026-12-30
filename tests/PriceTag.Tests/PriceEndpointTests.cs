using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PriceTag.Tests;

public class PriceEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Price_returns_the_gross_price()
    {
        var body = await factory.CreateClient().GetStringAsync("/price?net=19.99");

        Assert.Contains("\"gross\":23.99", body);
    }

    [Theory]
    [InlineData("/price?net=-5")]
    [InlineData("/price?net=10&discount=101")]
    [InlineData("/price?net=abc")]
    [InlineData("/price")]
    public async Task Bad_input_is_a_400(string url)
    {
        var response = await factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
