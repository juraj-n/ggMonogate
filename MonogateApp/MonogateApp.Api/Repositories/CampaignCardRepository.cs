using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public class CampaignCardRepository(MonogateDbContext dbContext) : ICampaignCardRepository
{
    public Task<List<Card>> GetByCampaignAsync(int campaignId) =>
        dbContext.Set<Card>()
            .AsNoTracking()
            .Where(card => card.CampaignId == campaignId)
            .OrderBy(card => card.Name)
            .ToListAsync();

    [SuppressMessage("Performance", "CA1862", Justification = "EF Core can't translate StringComparison")]
    public Task<bool> NameExistsAsync(int campaignId, string name) =>
        dbContext.Set<Card>().AnyAsync(card =>
            (card.CampaignId == null || card.CampaignId == campaignId)
            && card.Name.ToLower() == name.ToLower());

    public async Task AddAsync(Card card)
    {
        dbContext.Set<Card>().Add(card);
        await dbContext.SaveChangesAsync();
    }

    public Task<Card?> GetForUpdateAsync(int cardId, int campaignId) =>
    dbContext.Set<Card>()
        .SingleOrDefaultAsync(card => card.Id == cardId && card.CampaignId == campaignId);

    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();
}