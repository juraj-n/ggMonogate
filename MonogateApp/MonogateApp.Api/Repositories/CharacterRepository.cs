using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public class CharacterRepository(MonogateDbContext dbContext) : ICharacterRepository
{
    public async Task AddAsync(Character character)
    {
        dbContext.Characters.Add(character);
        await dbContext.SaveChangesAsync();
    }
}