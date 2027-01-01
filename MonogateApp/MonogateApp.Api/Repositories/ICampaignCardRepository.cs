using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public interface ICampaignCardRepository
{
    Task<List<Card>> GetByCampaignAsync(int campaignId);

    // Checks the campaign's cards and the built-in ones
    Task<bool> NameExistsAsync(int campaignId, string name);

    Task AddAsync(Card card);

    Task<Card?> GetForUpdateAsync(int cardId, int campaignId);

    Task SaveChangesAsync();
}