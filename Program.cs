using DemoMvcApp.Controllers;
using DemoMvcApp.Data;
using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<FirstAPI>(options=>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));  
var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/", () => "Lets Learn ASP.Net ");

app.Run();
