using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Dtos;
using Npgsql;

namespace MonogateApp.Api.Services;

public class CampaignCardService(
    ICampaignCardRepository cardRepository,
    ICampaignRepository campaignRepository) : ICampaignCardService
{
    public async Task<List<CardDto>?> GetByOwnerAsync(int ownerUserId)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);

        if (campaign is null)
        {
            return null;
        }

        var cards = await cardRepository.GetByCampaignAsync(campaign.Id);
        return [.. cards.Select(CardMapper.ToDto)];
    }

    public async Task<CreateCardResult> CreateAsync(int ownerUserId, CreateCardRequestDto request)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);

        if (campaign is null)
        {
            return new CreateCardResult(null);
        }

        if (await cardRepository.NameExistsAsync(campaign.Id, request.Name.Trim()))
        {
            return new CreateCardResult(null, IsNameTaken: true);
        }

        var card = CardFactory.Create(campaign.Id, request);

        try
        {
            await cardRepository.AddAsync(card);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return new CreateCardResult(null, IsNameTaken: true);
        }

        return new CreateCardResult(CardMapper.ToDto(card));
    }
}