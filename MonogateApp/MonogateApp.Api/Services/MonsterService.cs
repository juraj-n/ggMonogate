using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Dtos;
using Npgsql;

namespace MonogateApp.Api.Services;

public class MonsterService(
    IMonsterRepository monsterRepository,
    ICampaignRepository campaignRepository,
    IImageStorageService imageStorage) : IMonsterService
{
    private const string ImageFolder = "monsters";

    public async Task<ImageUploadResult> SetImageAsync(int monsterId, int ownerUserId, IFormFile file)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);
        var monster = campaign is null
            ? null
            : await monsterRepository.GetForUpdateAsync(monsterId, campaign.Id);

        if (monster is null)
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

            monster.ImagePath = imagePath;
            await monsterRepository.SaveChangesAsync();
            return ImageUploadResult.Success;
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException or DbUpdateException)
        {
            return ImageUploadResult.SaveFailed;
        }
    }

    public async Task<List<MonsterSummaryDto>?> GetAllAsync(int ownerUserId)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);

        if (campaign is null)
        {
            return null;
        }

        var monsters = await monsterRepository.GetByCampaignAsync(campaign.Id);
        return [.. monsters.Select(MonsterMapper.ToSummaryDto)];
    }

    public async Task<MonsterDetailsDto?> GetDetailsAsync(int monsterId, int ownerUserId)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);
        var monster = campaign is null
            ? null
            : await monsterRepository.GetDetailsAsync(monsterId, campaign.Id);

        return monster is null ? null : MonsterMapper.ToDetailsDto(monster);
    }

    public async Task<List<CardDto>?> GetDeckOptionsAsync(int ownerUserId)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);

        if (campaign is null)
        {
            return null;
        }

        var cards = await monsterRepository.GetDeckOptionsAsync(campaign.Id);
        return [.. cards.Select(CardMapper.ToDto)];
    }

    public async Task<CreateMonsterResult> CreateAsync(int ownerUserId, CreateMonsterRequestDto request)
    {
        var campaign = await campaignRepository.GetByOwnerAsync(ownerUserId);

        if (campaign is null)
        {
            return new(CreateMonsterError.NoCampaign);
        }

        if (await monsterRepository.NameExistsAsync(campaign.Id, request.Name.Trim()))
        {
            return new(CreateMonsterError.NameTaken);
        }

        if (!await AreCardsAllowedAsync(campaign.Id, request.CardIds))
        {
            return new(CreateMonsterError.InvalidCard);
        }

        return await SaveAsync(CreateMonster(campaign.Id, request));
    }

    private async Task<bool> AreCardsAllowedAsync(int campaignId, List<int> cardIds)
    {
        var options = await monsterRepository.GetDeckOptionsAsync(campaignId);
        var allowedIds = options.Select(card => card.Id).ToHashSet();
        return cardIds.All(allowedIds.Contains);
    }

    private async Task<CreateMonsterResult> SaveAsync(Monster monster)
    {
        try
        {
            await monsterRepository.AddAsync(monster);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return new(CreateMonsterError.NameTaken);
        }

        return new(CreateMonsterError.None, monster.Id);
    }

    private static Monster CreateMonster(int campaignId, CreateMonsterRequestDto request) => new()
    {
        CampaignId = campaignId,
        Name = request.Name.Trim(),
        Type = request.Type,
        MaxHp = request.MaxHp,
        ArmorClass = request.ArmorClass,
        Speed = request.Speed,
        Strength = request.Strength,
        Agility = request.Agility,
        Wisdom = request.Wisdom,
        Charisma = request.Charisma,
        Cards = [.. request.CardIds.Select(cardId => new MonsterCard { CardId = cardId })]
    };
}