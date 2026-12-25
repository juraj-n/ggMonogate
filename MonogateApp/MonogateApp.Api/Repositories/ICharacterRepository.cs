using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public interface ICharacterRepository
{
    Task AddAsync(Character character);
    Task<Character?> GetOwnedAsync(int id, int ownerUserId);
    Task SaveChangesAsync();
    Task<List<Character>> GetByOwnerAsync(int ownerUserId);
    Task<Character?> GetOwnedWithCardsAsync(int id, int ownerUserId);
}