using BigBangTheoryGame.Api.Models;
using BigBangTheoryGame.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BigBangTheoryGame.Api.Controllers;

[ApiController]
public class GameController(IGameService gameService) : ControllerBase
{
    [HttpGet("choices")]
    public IActionResult GetChoices() => Ok(gameService.GetAllChoices());

    [HttpGet("choice")]
    public async Task<IActionResult> GetRandomChoice(CancellationToken cancellationToken)
    {
        var choice = await gameService.GetRandomChoiceAsync(cancellationToken);
        return Ok(choice);
    }

    [HttpPost("play")]
    public async Task<IActionResult> Play([FromBody] PlayRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await gameService.PlayAsync(request.Player, request.PlayerId, cancellationToken);
        return Ok(result);
    }
}
