namespace BigBangTheoryGame.Infrastructure.Services.Interfaces;

public interface IRandomNumberService
{
    Task<int> GetRandomNumberAsync(CancellationToken cancellationToken = default);
}
