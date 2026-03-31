using BigBangTheoryGame.Infrastructure.Models;

namespace BigBangTheoryGame.Infrastructure.Services.Interfaces;

public interface IReportService
{
    Task<IReadOnlyList<ChoiceStatDto>> GetChoiceStatsAsync(CancellationToken cancellationToken = default);
}
