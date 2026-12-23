using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Definitions;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Enums;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Api.Services;

public class CharacterService(
    ICharacterRepository characterRepository,
    ICardService cardService,
    IImageStorageService imageStorage) : ICharacterService
{
    private const string SaveFailed = "Character could not be saved.";

    public async Task<CreateCharacterResult> CreateAsync(CreateCharacterRequestDto request, int ownerUserId)
    {
        var starterCards = await cardService.GetStarterCardsAsync();
        var error = CharacterValidator.Validate(request, starterCards);
        if (error is not null)
        {
            return new(null, error);
        }

        var character = BuildCharacter(request, ownerUserId, starterCards);
        try
        {
            await characterRepository.AddAsync(character);
        }
        catch (DbUpdateException)
        {
            return new(null, SaveFailed);
        }

        return new(character.Id, null);
    }

    public async Task<UploadImageResult> SetImageAsync(int characterId, int ownerUserId, IFormFile file)
    {
        var character = await characterRepository.GetOwnedAsync(characterId, ownerUserId);
        if (character is null)
        {
            return UploadImageResult.CharacterNotFound;
        }

        try
        {
            var path = await imageStorage.SaveAsync(file, UploadSettings.CharactersFolder);
            if (path is null)
            {
                return UploadImageResult.InvalidPicture;
            }

            character.ImagePath = path;
            await characterRepository.SaveChangesAsync();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or DbUpdateException)
        {
            return UploadImageResult.SaveFailed;
        }

        return UploadImageResult.Success;
    }

    private static Character BuildCharacter(
        CreateCharacterRequestDto request, int ownerUserId, IReadOnlyList<CardDto> starterCards)
    {
        var race = Races.Get(request.Race);
        var strength = GetScore(request, race, Ability.Strength);
        var maxHp = race.BaseMaxHp + CharacterRules.GetModifier(strength);
        List<int> deck = [race.TraitCardId, request.ArmorCardId, request.WeaponCardId, .. request.FreeCardIds];
        var spellCount = deck.Count(id => starterCards.Any(c => c.Id == id && c.Type == CardType.Spell));

        var character = new Character
        {
            OwnerUserId = ownerUserId,
            Name = request.Name.Trim(),
            Race = request.Race,
            MeleeProficiency = race.MeleeProficiency,
            RangedProficiency = race.RangedProficiency,
            ArmorProficiency = race.ArmorProficiency,
            SpeedMeters = race.SpeedMeters,
            Strength = strength,
            Agility = GetScore(request, race, Ability.Agility),
            Wisdom = GetScore(request, race, Ability.Wisdom),
            Charisma = GetScore(request, race, Ability.Charisma),
            MaxHp = maxHp,
            CurrentHp = maxHp,
            CurrentMana = CharacterRules.GetMaxMana(spellCount),
            HitDice = string.Empty,
            Languages = [.. race.Languages],
            Cards = [.. deck.Select(id => new CharacterCard { CardId = id })]
        };

        character.HitDice = $"1d{race.HitDieSize} + {character.Level}";
        if (request.ChosenLanguage is Language language)
        {
            character.Languages.Add(language);
        }

        return character;
    }

    private static int GetScore(CreateCharacterRequestDto request, RaceDefinition race, Ability ability)
    {
        var hasBonus = race.AbilityBonuses.Contains(ability) || request.BonusAbility == ability;
        return request.AbilityScores[ability] + (hasBonus ? Races.AbilityBonusValue : 0);
    }
}