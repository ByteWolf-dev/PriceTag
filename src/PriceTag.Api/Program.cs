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

app.MapGet("/price/bulk", (decimal net, int quantity) =>
{
    if (net < 0 || quantity < 1)
    {
        return Results.BadRequest("net must be 0 or more, quantity must be 1 or more.");
    }

    return Results.Ok(new { net, quantity, gross = BulkPrice.Gross(net, quantity) });
});

app.Run();
