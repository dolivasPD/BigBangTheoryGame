using BigBangTheoryGame.Api.Models;

namespace BigBangTheoryGame.Api.Services.Interfaces;

public interface IGameService
{
    IReadOnlyList<Choice> GetAllChoices();
    Task<Choice> GetRandomChoiceAsync(CancellationToken cancellationToken = default);
    Task<PlayResult> PlayAsync(int playerChoiceId, string? playerId, CancellationToken cancellationToken = default);
}
