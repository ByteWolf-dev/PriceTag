using PriceTag.Api;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/price", (decimal net, int discount = 0) =>
{
    if (net < 0 || discount is < 0 or > 100)
    {
        return Results.BadRequest("net must be 0 or more, discount between 0 and 100.");
    }

    return Results.Ok(new { net, discount, gross = PriceCalculator.Gross(net, discount) });
});

app.Run();
