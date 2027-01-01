using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public class EncounterService(
    IEncounterRepository encounterRepository,
    ICampaignRepository campaignRepository) : IEncounterService
{
    public async Task<List<EncounterDto>?> GetByOwnerAsync(int ownerUserId)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);

        if (campaign is null)
        {
            return null;
        }

        var encounters = await encounterRepository.GetByCampaignAsync(campaign.Id);
        return encounters.Select(ToDto).ToList();
    }

    public async Task<EncounterDto?> CreateAsync(int ownerUserId, CreateEncounterRequestDto request)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);

        if (campaign is null)
        {
            return null;
        }

        var encounter = new Encounter
        {
            CampaignId = campaign.Id,
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim()
        };

        await encounterRepository.AddAsync(encounter);
        return ToDto(encounter);
    }

    private static EncounterDto ToDto(Encounter encounter) => new()
    {
        Id = encounter.Id,
        Name = encounter.Name,
        Description = encounter.Description
    };
}