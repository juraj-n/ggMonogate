using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Dtos;
using Npgsql;

namespace MonogateApp.Api.Services;

public class CampaignCardService(
    ICampaignCardRepository cardRepository,
    ICampaignRepository campaignRepository,
    IImageStorageService imageStorage) : ICampaignCardService
{
    private const string ImageFolder = "cards";

    public async Task<ImageUploadResult> SetImageAsync(int cardId, int ownerUserId, IFormFile file)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);
        var card = campaign is null
            ? null
            : await cardRepository.GetForUpdateAsync(cardId, campaign.Id);

        if (card is null)
        {
            return ImageUploadResult.NotFound;
        }

        try
        {
            var imagePath = await imageStorage.SaveAsync(file, ImageFolder);

            if (imagePath is null)
            {
                return ImageUploadResult.InvalidPicture;
            }

            card.ImagePath = imagePath;
            await cardRepository.SaveChangesAsync();
            return ImageUploadResult.Success;
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException or DbUpdateException)
        {
            return ImageUploadResult.SaveFailed;
        }
    }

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