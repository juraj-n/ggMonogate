using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public interface IMonsterRepository
{
    Task<List<Monster>> GetByCampaignAsync(int campaignId);
    Task<Monster?> GetDetailsAsync(int monsterId, int campaignId);
    Task<Monster?> GetForUpdateAsync(int monsterId, int campaignId);
    Task<List<Card>> GetDeckOptionsAsync(int campaignId);
    Task<bool> NameExistsAsync(int campaignId, string name);
    Task AddAsync(Monster monster);
    Task SaveChangesAsync();
}