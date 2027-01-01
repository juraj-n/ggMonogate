using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public class EncounterRepository(MonogateDbContext dbContext) : IEncounterRepository
{
    public Task<List<Encounter>> GetByCampaignAsync(int campaignId) =>
        dbContext.Encounters
            .AsNoTracking()
            .Where(encounter => encounter.CampaignId == campaignId)
            .OrderByDescending(encounter => encounter.Id)
            .ToListAsync();

    public async Task AddAsync(Encounter encounter)
    {
        dbContext.Encounters.Add(encounter);
        await dbContext.SaveChangesAsync();
    }
}