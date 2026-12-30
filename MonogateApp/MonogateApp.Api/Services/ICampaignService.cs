using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public interface ICampaignService
{
    Task<CampaignDto?> GetByOwnerAsync(int ownerUserId);

    // Returns null if the user already has a campaign
    Task<CampaignDto?> CreateAsync(int ownerUserId, string name);
}