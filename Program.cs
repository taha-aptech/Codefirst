using Codefirst.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<myContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("dbcon")
    ));
builder.Services.AddMvc();

var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=student}/{action=index}");

app.Run();
