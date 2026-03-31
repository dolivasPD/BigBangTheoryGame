using BigBangTheoryGame.Infrastructure.Data;
using BigBangTheoryGame.Infrastructure.Models;
using BigBangTheoryGame.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace BigBangTheoryGame.Tests;

public class ScoreboardServiceTests
{
    private static ScoreboardService CreateService()
    {
        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ScoreboardService(new GameDbContext(options));
    }

    private static ScoreEntry MakeEntry(string result, DateTime playedAt, string? playerId = null) => new()
    {
        Id = Guid.NewGuid(),
        Result = result,
        PlayerChoice = 1,
        ComputerChoice = 2,
        PlayedAt = playedAt,
        PlayerId = playerId
    };

    [Fact]
    public void GetRecent_ReturnsEntriesOrderedByDescendingDate()
    {
        var svc = CreateService();
        var now = DateTime.UtcNow;

        svc.Record(MakeEntry("win", now.AddSeconds(-10)));
        svc.Record(MakeEntry("lose", now.AddSeconds(-5)));
        svc.Record(MakeEntry("tie", now));

        var results = svc.GetRecent();

        Assert.Equal("tie", results[0].Result);
        Assert.Equal("lose", results[1].Result);
        Assert.Equal("win", results[2].Result);
    }

    [Fact]
    public void Record_DropsOldestWhenOverCapacity()
    {
        var svc = CreateService();
        var now = DateTime.UtcNow;

        for (int i = 0; i < 10; i++)
            svc.Record(MakeEntry("win", now.AddSeconds(i)));

        svc.Record(MakeEntry("newest", now.AddSeconds(100)));

        var results = svc.GetRecent();
        Assert.Equal(10, results.Count);
        Assert.Contains(results, e => e.Result == "newest");
    }

    [Fact]
    public void Reset_ClearsAllEntries()
    {
        var svc = CreateService();
        svc.Record(MakeEntry("win", DateTime.UtcNow));
        svc.Record(MakeEntry("lose", DateTime.UtcNow));

        svc.Reset();

        Assert.Empty(svc.GetRecent());
    }

    [Fact]
    public void GetRecent_FiltersByPlayerId()
    {
        var svc = CreateService();
        var now = DateTime.UtcNow;

        svc.Record(MakeEntry("win", now, "alice"));
        svc.Record(MakeEntry("lose", now.AddSeconds(1), "bob"));
        svc.Record(MakeEntry("tie", now.AddSeconds(2), "alice"));

        var aliceResults = svc.GetRecent("alice");

        Assert.Equal(2, aliceResults.Count);
        Assert.All(aliceResults, e => Assert.Equal("alice", e.PlayerId));
    }

    [Fact]
    public void GetRecent_RespectsCountParameter()
    {
        var svc = CreateService();
        var now = DateTime.UtcNow;

        for (int i = 0; i < 5; i++)
            svc.Record(MakeEntry("win", now.AddSeconds(i)));

        Assert.Equal(3, svc.GetRecent(count: 3).Count);
    }
}
