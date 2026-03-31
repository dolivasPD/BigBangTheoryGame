using System.Data;
using BigBangTheoryGame.Infrastructure.Models;
using BigBangTheoryGame.Infrastructure.Services.Interfaces;
using Dapper;

namespace BigBangTheoryGame.Infrastructure.Services;

public class ReportService(IDbConnection connection) : IReportService
{
    private const string ChoiceStatsQuery = """
        SELECT
            PlayerChoice   AS ChoiceId,
            COUNT(*)       AS TimesChosen,
            SUM(CASE WHEN Result = 'win'  THEN 1 ELSE 0 END) AS Wins,
            SUM(CASE WHEN Result = 'lose' THEN 1 ELSE 0 END) AS Losses,
            SUM(CASE WHEN Result = 'tie'  THEN 1 ELSE 0 END) AS Ties
        FROM ScoreEntries
        GROUP BY PlayerChoice
        ORDER BY TimesChosen DESC
        """;

    public async Task<IReadOnlyList<ChoiceStatDto>> GetChoiceStatsAsync(CancellationToken cancellationToken = default)
    {
        var command = new CommandDefinition(ChoiceStatsQuery, cancellationToken: cancellationToken);
        var results = await connection.QueryAsync<ChoiceStatDto>(command);
        return results.ToList().AsReadOnly();
    }
}
