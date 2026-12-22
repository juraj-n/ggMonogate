using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Constants;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Enums;

namespace MonogateApp.Api.Services;

public class CardService(ICardRepository cardRepository) : ICardService
{
    public async Task<IReadOnlyList<CardDto>> GetStarterCardsAsync()
    {
        var cards = await cardRepository.GetByIdsAsync(StarterCards.Ids);
        return [.. cards.Select(ToDto)];
    }

    private static CardDto ToDto(Card card)
    {
        var dto = new CardDto
        {
            Id = card.Id,
            Name = card.Name,
            Description = card.Description,
            ActionCost = card.ActionCost,
            UsageLimit = card.UsageLimit,
            ImagePath = card.ImagePath
        };

        return card switch
        {
            WeaponCard w => dto with
            {
                Type = CardType.Weapon,
                WeaponType = w.WeaponType,
                WeaponRange = w.WeaponRange,
                RangeMeters = w.RangeMeters,
                MaxRangeMeters = w.MaxRangeMeters,
                OnHitBonus = w.OnHitBonus
            },
            ArmorCard a => dto with
            {
                Type = CardType.Armor,
                ArmorType = a.ArmorType,
                Material = a.Material,
                ArmorClassModifier = a.ArmorClassModifier
            },
            SpellCard s => dto with
            {
                Type = CardType.Spell,
                ManaCost = s.ManaCost,
                CastingTimeRounds = s.CastingTimeRounds,
                DurationRounds = s.DurationRounds,
                RangeText = s.RangeText,
                OnHitBonus = s.OnHitBonus
            },
            TraitCard => dto with { Type = CardType.Trait },
            TrinketCard => dto with { Type = CardType.Trinket },
            ConsumableCard => dto with { Type = CardType.Consumable },
            LootCard => dto with { Type = CardType.Loot },
            _ => throw new InvalidOperationException($"Unknown card type: {card.GetType().Name}")
        };
    }
}