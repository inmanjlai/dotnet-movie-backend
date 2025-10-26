using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=movies.db"));

var app = builder.Build();

app.MapControllers();
app.MapGet("/", () => "Movies Backend");

app.Run();
