namespace BigBangTheoryGame.Infrastructure.Models;

public class ChoiceStatDto
{
    public int ChoiceId { get; set; }
    public int TimesChosen { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int Ties { get; set; }
}
