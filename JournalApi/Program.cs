using JournalApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var dbFolder = Directory.Exists("/app/data")
    ? "/app/data"
    : AppContext.BaseDirectory;
var dbPath = Path.Combine(dbFolder, "journal.db");

builder.Services.AddDbContext<JournalDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbCtx = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
    dbCtx.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();