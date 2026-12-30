using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public class CampaignRepository(MonogateDbContext dbContext) : ICampaignRepository
{
    public Task<Campaign?> GetByOwnerAsync(int ownerUserId) =>
        dbContext.Campaigns
            .AsNoTracking()
            .SingleOrDefaultAsync(campaign => campaign.OwnerUserId == ownerUserId);

    public Task<bool> JoinCodeExistsAsync(string joinCode) =>
        dbContext.Campaigns.AnyAsync(campaign => campaign.JoinCode == joinCode);

    public async Task AddAsync(Campaign campaign)
    {
        dbContext.Campaigns.Add(campaign);
        await dbContext.SaveChangesAsync();
    }
}