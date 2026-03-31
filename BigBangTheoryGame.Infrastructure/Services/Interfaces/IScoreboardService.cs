using BigBangTheoryGame.Infrastructure.Models;

namespace BigBangTheoryGame.Infrastructure.Services.Interfaces;

public interface IScoreboardService
{
    void Record(ScoreEntry entry);
    IReadOnlyList<ScoreEntry> GetRecent(string? playerId = null, int count = 10);
    void Reset();
}
