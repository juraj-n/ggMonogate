using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MonogateApp.Api.Repositories;

public class CharacterRepository(MonogateDbContext dbContext) : ICharacterRepository
{
    public async Task AddAsync(Character character)
    {
        dbContext.Characters.Add(character);
        await dbContext.SaveChangesAsync();
    }

    public Task<Character?> GetOwnedAsync(int id, int ownerUserId) =>
        dbContext.Characters.SingleOrDefaultAsync(c => c.Id == id && c.OwnerUserId == ownerUserId);

    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();

    public Task<List<Character>> GetByOwnerAsync(int ownerUserId) =>
    dbContext.Set<Character>()
        .AsNoTracking()
        .Where(character => character.OwnerUserId == ownerUserId)
        .OrderByDescending(character => character.Id)
        .ToListAsync();

    public Task<Character?> GetOwnedWithCardsAsync(int id, int ownerUserId) =>
    dbContext.Characters
        .AsNoTracking()
        .Include(c => c.Cards)
        .ThenInclude(characterCard => characterCard.Card)
        .SingleOrDefaultAsync(c => c.Id == id && c.OwnerUserId == ownerUserId);
}