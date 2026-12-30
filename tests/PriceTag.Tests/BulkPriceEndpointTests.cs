using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PriceTag.Tests;

public class BulkPriceEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Bulk_price_returns_the_total_gross_price()
    {
        var body = await factory.CreateClient().GetStringAsync("/price/bulk?net=10&quantity=50");

        Assert.Contains("\"gross\":528.00", body);
    }

    [Theory]
    [InlineData("/price/bulk?net=10&quantity=0")]
    [InlineData("/price/bulk?net=-5&quantity=10")]
    [InlineData("/price/bulk?net=10")]
    public async Task Bad_input_is_a_400(string url)
    {
        var response = await factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
