var builder = WebApplication.CreateBuilder(args); // Important that the builder and app objects and variables

builder.Services.AddControllers();
builder.Services.AddOpenApiDocument(); // Needs to be after the builder is instanciated and before the builder.Build()

var app = builder.Build();

app.MapControllers();
app.UseOpenApi();
app.UseSwaggerUi();

app.Run();