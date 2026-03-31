using BigBangTheoryGame.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace BigBangTheoryGame.Infrastructure.Data;

public class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<ScoreEntry> ScoreEntries => Set<ScoreEntry>();
}
