using Microsoft.EntityFrameworkCore;
using SkillOntologyService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// ? Postgres (Npgsql)
builder.Services.AddDbContext<SkillOntologyDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// ? Auto-migrate at startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SkillOntologyDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
