using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public interface IEncounterRepository
{
    Task<List<Encounter>> GetByCampaignAsync(int campaignId);

    Task AddAsync(Encounter encounter);
}