using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public class CardRepository(MonogateDbContext dbContext) : ICardRepository
{
    public Task<List<Card>> GetByIdsAsync(IReadOnlyCollection<int> ids) =>
        dbContext.Cards
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .OrderBy(c => c.Id)
            .ToListAsync();
}