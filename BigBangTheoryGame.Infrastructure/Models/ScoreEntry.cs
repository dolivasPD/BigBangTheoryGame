namespace BigBangTheoryGame.Infrastructure.Models;

public class ScoreEntry
{
    public Guid Id { get; set; }
    public string? PlayerId { get; set; }
    public int PlayerChoice { get; set; }
    public int ComputerChoice { get; set; }
    public string Result { get; set; } = string.Empty;
    public DateTime PlayedAt { get; set; }
}
