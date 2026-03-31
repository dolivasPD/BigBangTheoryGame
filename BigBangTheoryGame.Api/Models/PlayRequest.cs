using System.ComponentModel.DataAnnotations;

namespace BigBangTheoryGame.Api.Models;

public class PlayRequest
{
    [Required]
    [Range(1, 5)]
    public int Player { get; set; }

    public string? PlayerId { get; set; }
}
