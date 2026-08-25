var builder = WebApplication.CreateBuilder(args); // Important that the builder and app objects and variables

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();