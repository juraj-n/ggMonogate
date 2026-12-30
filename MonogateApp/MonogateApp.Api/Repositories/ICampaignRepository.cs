using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public interface ICampaignRepository
{
    Task<Campaign?> GetByOwnerAsync(int ownerUserId);

    Task<bool> JoinCodeExistsAsync(string joinCode);

    Task AddAsync(Campaign campaign);
}