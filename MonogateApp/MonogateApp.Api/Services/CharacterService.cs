using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Definitions;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Enums;
using MonogateApp.Shared.Validation;
using MonogateApp.Shared.Constants;

namespace MonogateApp.Api.Services;

public class CharacterService(
    ICharacterRepository characterRepository,
    IImageStorageService imageStorage) : ICharacterService
{
    private const string SaveFailed = "Character could not be saved.";

    public async Task<CreateCharacterResult> CreateAsync(CreateCharacterRequestDto request, int ownerUserId)
    {
        var error = CharacterValidator.Validate(request);
        if (error is not null)
        {
            return new(null, error);
        }

        var character = BuildCharacter(request, ownerUserId);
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

    private static Character BuildCharacter(CreateCharacterRequestDto request, int ownerUserId)
    {
        var race = Races.Get(request.Race);
        var strength = GetScore(request, race, Ability.Strength);
        var maxHp = race.BaseMaxHp + CharacterRules.GetModifier(strength);
        var deck = StarterCards.BuildDeck(race.TraitCardId, request.WeaponCardId, request.SpellCardIds);

        var character = new Character
        {
            OwnerUserId = ownerUserId,
            Name = request.Name.Trim(),
            Race = request.Race,
            MeleeProficiency = race.MeleeProficiency,
            RangedProficiency = race.RangedProficiency,
            ArmorProficiency = race.ArmorProficiency,
            HasShieldProficiency = race.HasShieldProficiency,
            SpeedMeters = race.SpeedMeters,
            Strength = strength,
            Agility = GetScore(request, race, Ability.Agility),
            Wisdom = GetScore(request, race, Ability.Wisdom),
            Charisma = GetScore(request, race, Ability.Charisma),
            MaxHp = maxHp,
            CurrentHp = maxHp,
            CurrentMana = CharacterRules.GetMaxMana(request.SpellCardIds.Count),
            Credits = CharacterRules.StartingCredits,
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

    public async Task<CharacterDetailsDto?> GetDetailsAsync(int id, int ownerUserId)
    {
        var character = await characterRepository.GetOwnedWithCardsAsync(id, ownerUserId);
        return character is null ? null : ToDetailsDto(character);
    }

    private static CharacterDetailsDto ToDetailsDto(Character character)
    {
        List<CardDto> cards = [.. character.Cards.Select(c => CardMapper.ToDto(c.Card!))];
        var spellCount = cards.Count(card => card.Type == CardType.Spell);

        return new CharacterDetailsDto
        {
            Id = character.Id,
            Name = character.Name,
            Race = character.Race,
            Level = character.Level,
            ImagePath = character.ImagePath,
            Strength = character.Strength,
            Agility = character.Agility,
            Wisdom = character.Wisdom,
            Charisma = character.Charisma,
            CurrentHp = character.CurrentHp,
            MaxHp = character.MaxHp,
            TemporaryHp = character.TemporaryHp,
            ShieldHp = character.ShieldHp,
            HitDice = character.HitDice,
            CurrentMana = character.CurrentMana,
            MaxMana = CharacterRules.GetMaxMana(spellCount),
            SpeedMeters = character.SpeedMeters,
            Credits = character.Credits,
            MeleeProficiency = character.MeleeProficiency,
            RangedProficiency = character.RangedProficiency,
            ArmorProficiency = character.ArmorProficiency,
            HasShieldProficiency = character.HasShieldProficiency,
            Languages = character.Languages,
            Cards = cards
        };
    }

    private static int GetScore(CreateCharacterRequestDto request, RaceDefinition race, Ability ability)
    {
        var hasBonus = race.AbilityBonuses.Contains(ability) || request.BonusAbility == ability;
        return request.AbilityScores[ability] + (hasBonus ? Races.AbilityBonusValue : 0);
    }

    public async Task<List<CharacterSummaryDto>> GetOwnAsync(int ownerUserId)
    {
        var characters = await characterRepository.GetByOwnerAsync(ownerUserId);

        return [.. characters
            .Select(character => new CharacterSummaryDto
            {
                Id = character.Id,
                Name = character.Name,
                Race = character.Race,
                ImagePath = character.ImagePath
            })];
    }
}