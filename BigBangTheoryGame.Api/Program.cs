using System.Data;
using BigBangTheoryGame.Api.Middleware;
using BigBangTheoryGame.Api.Services;
using BigBangTheoryGame.Api.Services.Interfaces;
using BigBangTheoryGame.Infrastructure.Data;
using BigBangTheoryGame.Infrastructure.Services;
using BigBangTheoryGame.Infrastructure.Services.Interfaces;
using BigBangTheoryGame.Infrastructure.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "BigBangTheoryGame API", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:3000", "https://codechallenge.boohma.com")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.Configure<ExternalServicesOptions>(
    builder.Configuration.GetSection(ExternalServicesOptions.SectionName));

// Shared-cache in-memory SQLite: multiple connections see the same database.
// The keep-alive connection prevents it from being destroyed between requests.
const string InMemoryCs = "Data Source=BigBangTheoryGame;Mode=Memory;Cache=Shared";
var keepAlive = new SqliteConnection(InMemoryCs);
keepAlive.Open();

builder.Services.AddDbContext<GameDbContext>(opt => opt.UseSqlite(InMemoryCs));
builder.Services.AddTransient<IDbConnection>(_ => new SqliteConnection(InMemoryCs));

builder.Services.AddHttpClient<IRandomNumberService, RandomNumberService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddScoped<IScoreboardService, ScoreboardService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IGameService, GameService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GameDbContext>().Database.EnsureCreated();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "BigBangTheoryGame API v1"));
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
