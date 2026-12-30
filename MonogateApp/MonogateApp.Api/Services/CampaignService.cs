using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Validation;
using Npgsql;

namespace MonogateApp.Api.Services;

public class CampaignService(ICampaignRepository campaignRepository) : ICampaignService
{
    public async Task<CampaignDto?> GetByOwnerAsync(int ownerUserId)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);
        return campaign is null ? null : ToDto(campaign);
    }

    public async Task<CampaignDto?> CreateAsync(int ownerUserId, string name)
    {
        if (await campaignRepository.GetByOwnerAsync(ownerUserId) is not null)
        {
            return null;
        }

        var campaign = new Campaign
        {
            Name = name.Trim(),
            JoinCode = await GenerateJoinCodeAsync(),
            OwnerUserId = ownerUserId
        };

        try
        {
            await campaignRepository.AddAsync(campaign);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return null;
        }

        return ToDto(campaign);
    }

    private async Task<string> GenerateJoinCodeAsync()
    {
        string joinCode;

        do
        {
            joinCode = RandomNumberGenerator.GetString(
                CampaignRules.JoinCodeCharacters, CampaignRules.JoinCodeLength);
        }
        while (await campaignRepository.JoinCodeExistsAsync(joinCode));

        return joinCode;
    }

    private static CampaignDto ToDto(Campaign campaign) => new()
    {
        Id = campaign.Id,
        Name = campaign.Name,
        JoinCode = campaign.JoinCode
    };
}