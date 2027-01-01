using MonogateApp.Api.Data.Entities;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Enums;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Api.Services;

public static class CardFactory
{
    public static Card Create(int campaignId, CreateCardRequestDto request)
    {
        var name = request.Name.Trim();

        Card card = request.Type switch
        {
            CardType.Trait => new TraitCard { Name = name },
            CardType.Armor => CreateArmor(name, request),
            CardType.Weapon => CreateWeapon(name, request),
            CardType.Spell => CreateSpell(name, request),
            CardType.Trinket => new TrinketCard { Name = name },
            CardType.Consumable => new ConsumableCard { Name = name },
            CardType.Loot => new LootCard { Name = name },
            _ => throw new ArgumentOutOfRangeException(nameof(request))
        };

        card.CampaignId = campaignId;
        card.Description = request.Description?.Trim() ?? string.Empty;
        card.ActionCost = CardRules.GetActionCost(request.Type, request.ActionCost);
        card.UsageLimit = CardRules.GetUsageLimit(request.Type, request.UsageLimit);
        return card;
    }

    private static ArmorCard CreateArmor(string name, CreateCardRequestDto request) => new()
    {
        Name = name,
        ArmorType = request.ArmorType,
        ArmorClassModifier = request.ArmorClassModifier,
        Material = request.Material!.Trim()
    };

    private static WeaponCard CreateWeapon(string name, CreateCardRequestDto request)
    {
        var isRanged = request.WeaponRange == WeaponRange.Ranged;

        return new WeaponCard
        {
            Name = name,
            WeaponType = request.WeaponType,
            WeaponRange = request.WeaponRange,
            RangeMeters = isRanged ? request.RangeMeters : null,
            MaxRangeMeters = isRanged ? request.MaxRangeMeters : null,
            OnHitBonus = TrimToNull(request.OnHitBonus)
        };
    }

    private static SpellCard CreateSpell(string name, CreateCardRequestDto request) => new()
    {
        Name = name,
        ManaCost = request.ManaCost,
        CastingTimeRounds = request.CastingTimeRounds,
        DurationRounds = request.DurationRounds,
        OnHitBonus = TrimToNull(request.OnHitBonus)
    };

    private static string? TrimToNull(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}