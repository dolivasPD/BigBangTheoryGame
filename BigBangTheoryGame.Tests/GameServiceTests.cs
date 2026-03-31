using BigBangTheoryGame.Api.Services;
using BigBangTheoryGame.Infrastructure.Models;
using BigBangTheoryGame.Infrastructure.Services.Interfaces;
using Moq;

namespace BigBangTheoryGame.Tests;

public class GameServiceTests
{
    private static GameService CreateService(int randomNumber, out Mock<IScoreboardService> scoreboardMock)
    {
        var randomSvc = new Mock<IRandomNumberService>();
        randomSvc
            .Setup(x => x.GetRandomNumberAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(randomNumber);

        scoreboardMock = new Mock<IScoreboardService>();
        return new GameService(randomSvc.Object, scoreboardMock.Object);
    }

    private static int ToRandomNumber(int choiceId) => (choiceId - 1) * 20 + 1;

    [Fact]
    public void GetAllChoices_ReturnsFiveChoices()
    {
        var svc = CreateService(1, out _);
        var choices = svc.GetAllChoices();

        Assert.Equal(5, choices.Count);
        Assert.Equal(["rock", "paper", "scissors", "lizard", "spock"], choices.Select(c => c.Name));
    }

    [Theory]
    [InlineData(1, "rock")]
    [InlineData(21, "paper")]
    [InlineData(41, "scissors")]
    [InlineData(61, "lizard")]
    [InlineData(81, "spock")]
    [InlineData(20, "rock")]
    [InlineData(100, "spock")]
    public async Task GetRandomChoiceAsync_BucketsNumberCorrectly(int randomNumber, string expectedName)
    {
        var svc = CreateService(randomNumber, out _);
        var choice = await svc.GetRandomChoiceAsync();
        Assert.Equal(expectedName, choice.Name);
    }

    [Theory]
    [InlineData(1, 1, "tie")]
    [InlineData(2, 2, "tie")]
    [InlineData(3, 3, "tie")]
    [InlineData(4, 4, "tie")]
    [InlineData(5, 5, "tie")]
    [InlineData(1, 3, "win")]
    [InlineData(1, 4, "win")]
    [InlineData(1, 2, "lose")]
    [InlineData(1, 5, "lose")]
    [InlineData(2, 1, "win")]
    [InlineData(2, 5, "win")]
    [InlineData(2, 3, "lose")]
    [InlineData(2, 4, "lose")]
    [InlineData(3, 2, "win")]
    [InlineData(3, 4, "win")]
    [InlineData(3, 1, "lose")]
    [InlineData(3, 5, "lose")]
    [InlineData(4, 2, "win")]
    [InlineData(4, 5, "win")]
    [InlineData(4, 1, "lose")]
    [InlineData(4, 3, "lose")]
    [InlineData(5, 1, "win")]
    [InlineData(5, 3, "win")]
    [InlineData(5, 2, "lose")]
    [InlineData(5, 4, "lose")]
    public async Task PlayAsync_ReturnsCorrectOutcome(int playerChoice, int computerChoiceId, string expected)
    {
        var svc = CreateService(ToRandomNumber(computerChoiceId), out _);
        var result = await svc.PlayAsync(playerChoice, null);

        Assert.Equal(expected, result.Results);
        Assert.Equal(playerChoice, result.Player);
        Assert.Equal(computerChoiceId, result.Computer);
    }

    [Fact]
    public async Task PlayAsync_RecordsResultToScoreboard()
    {
        var svc = CreateService(ToRandomNumber(3), out var scoreboardMock);
        await svc.PlayAsync(1, "player1");

        scoreboardMock.Verify(x => x.Record(It.Is<ScoreEntry>(e =>
            e.PlayerChoice == 1 &&
            e.ComputerChoice == 3 &&
            e.Result == "win" &&
            e.PlayerId == "player1"
        )), Times.Once);
    }
}
