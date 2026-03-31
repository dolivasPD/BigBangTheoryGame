using BigBangTheoryGame.Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BigBangTheoryGame.Api.Controllers;

[ApiController]
[Route("scoreboard")]
public class ScoreboardController(
    IScoreboardService scoreboardService,
    IReportService reportService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetScoreboard([FromQuery] string? playerId) =>
        Ok(scoreboardService.GetRecent(playerId));

    [HttpGet("stats")]
    public async Task<IActionResult> GetChoiceStats(CancellationToken cancellationToken)
    {
        var stats = await reportService.GetChoiceStatsAsync(cancellationToken);
        return Ok(stats);
    }

    [HttpDelete]
    public IActionResult ResetScoreboard()
    {
        scoreboardService.Reset();
        return NoContent();
    }
}
