using BigBangTheoryGame.Infrastructure.Data;
using BigBangTheoryGame.Infrastructure.Models;
using BigBangTheoryGame.Infrastructure.Services.Interfaces;

namespace BigBangTheoryGame.Infrastructure.Services;

public class ScoreboardService(GameDbContext context) : IScoreboardService
{
    private const int MaxEntries = 10;

    public void Record(ScoreEntry entry)
    {
        context.ScoreEntries.Add(entry);
        context.SaveChanges();

        var overflow = context.ScoreEntries
            .OrderByDescending(e => e.PlayedAt)
            .Skip(MaxEntries)
            .ToList();

        if (overflow.Count > 0)
        {
            context.ScoreEntries.RemoveRange(overflow);
            context.SaveChanges();
        }
    }

    public IReadOnlyList<ScoreEntry> GetRecent(string? playerId = null, int count = 10)
    {
        var query = context.ScoreEntries.AsQueryable();

        if (!string.IsNullOrWhiteSpace(playerId))
            query = query.Where(e => e.PlayerId == playerId);

        return [.. query.OrderByDescending(e => e.PlayedAt).Take(count)];
    }

    public void Reset()
    {
        context.ScoreEntries.RemoveRange(context.ScoreEntries.ToList());
        context.SaveChanges();
    }
}
