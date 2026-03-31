using BigBangTheoryGame.Api.Models;
using BigBangTheoryGame.Api.Services.Interfaces;
using BigBangTheoryGame.Infrastructure.Models;
using BigBangTheoryGame.Infrastructure.Services.Interfaces;

namespace BigBangTheoryGame.Api.Services;

public class GameService(IRandomNumberService randomNumberService, IScoreboardService scoreboardService) : IGameService
{
    private static readonly IReadOnlyList<Choice> Choices =
    [
        new() { Id = 1, Name = "rock" },
        new() { Id = 2, Name = "paper" },
        new() { Id = 3, Name = "scissors" },
        new() { Id = 4, Name = "lizard" },
        new() { Id = 5, Name = "spock" }
    ];

    // what each choice beats
    private static readonly IReadOnlyDictionary<int, HashSet<int>> WinMap = new Dictionary<int, HashSet<int>>
    {
        { 1, [3, 4] },
        { 2, [1, 5] },
        { 3, [2, 4] },
        { 4, [2, 5] },
        { 5, [1, 3] }
    };

    public IReadOnlyList<Choice> GetAllChoices() => Choices;

    public async Task<Choice> GetRandomChoiceAsync(CancellationToken cancellationToken = default)
    {
        var number = await randomNumberService.GetRandomNumberAsync(cancellationToken);
        var index = Math.Clamp((number - 1) / 20, 0, 4);
        return Choices[index];
    }

    public async Task<PlayResult> PlayAsync(int playerChoiceId, string? playerId, CancellationToken cancellationToken = default)
    {
        var computerChoice = await GetRandomChoiceAsync(cancellationToken);
        var outcome = DetermineOutcome(playerChoiceId, computerChoice.Id);

        scoreboardService.Record(new ScoreEntry
        {
            Id = Guid.NewGuid(),
            PlayerId = playerId,
            PlayerChoice = playerChoiceId,
            ComputerChoice = computerChoice.Id,
            Result = outcome,
            PlayedAt = DateTime.UtcNow
        });

        return new PlayResult
        {
            Results = outcome,
            Player = playerChoiceId,
            Computer = computerChoice.Id
        };
    }

    private static string DetermineOutcome(int player, int computer)
    {
        if (player == computer) return "tie";
        return WinMap[player].Contains(computer) ? "win" : "lose";
    }
}
