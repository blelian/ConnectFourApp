var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello Blessing from ASP.NET Core!");


app.Run();
