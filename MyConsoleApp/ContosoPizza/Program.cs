using ContosoPizza;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Generate sales summary at startup
var salesData = new Dictionary<string, decimal>
{
    { "PizzaSales_Jan.txt", 12345.67m },
    { "PizzaSales_Feb.txt", 8901.23m },
    { "PizzaSales_Mar.txt", 4567.89m }
};
SalesReport.GenerateReport(salesData, "SalesSummary.txt");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
