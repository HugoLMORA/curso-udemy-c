using Microsoft.EntityFrameworkCore;
using WebApi2.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var DbConetionString = builder.Configuration.GetConnectionString("ConexionSql");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(DbConetionString));

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
