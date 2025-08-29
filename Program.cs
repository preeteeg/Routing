var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

// This endpoint retrieves a list of WeatherForecast items
app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");


// This endpoint echoes back the WeatherForecast object sent in the request body
app.MapPost("/echo", (WeatherForecast forecast) => forecast)
    .WithName("EchoWeatherForecast");


// This endpoint deletes a WeatherForecast item by its ID

app.MapDelete("/delete/{id:int}", (int id) => Results.Ok($"Deleted item with id {id}"))
    .WithName("DeleteItem");


// This endpoint updates a WeatherForecast item by its ID
app.MapPut("/update/{id:int}", (int id, WeatherForecast forecast) => Results.Ok($"Updated item with id {id}"))
    .WithName("UpdateItem");


app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
