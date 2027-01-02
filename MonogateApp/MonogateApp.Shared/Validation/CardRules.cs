using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Validation;

public static class CardRules
{
    // IDs below this are reserved for seeded cards
    public const int CustomCardIdStart = 1000;

    public const int NameMaxLength = 20;
    public const int DescriptionMaxLength = 150;
    public const int ShortDescriptionMaxLength = 90;
    public const int OnHitBonusMaxLength = 11;
    public const int MaterialMaxLength = 30;

    public const int ArmorClassModifierMaxLength = 10;
    public const int MaxRangeMeters = 100;
    public const int MaxManaCost = 20;
    public const int MaxCastingTimeRounds = 100;
    public const int MaxDurationRounds = 1000;

    public static int GetDescriptionMaxLength(CardType type) =>
        type is CardType.Weapon or CardType.Spell ? ShortDescriptionMaxLength : DescriptionMaxLength;

    public static bool CanChooseActionCost(CardType type) =>
        type is CardType.Trait or CardType.Spell or CardType.Consumable or CardType.Loot;

    public static bool CanChooseUsageLimit(CardType type) =>
        type is CardType.Trait or CardType.Loot;

    public static ActionCost GetActionCost(CardType type, ActionCost chosen) =>
        CanChooseActionCost(type) ? chosen
        : type == CardType.Weapon ? ActionCost.Action
        : ActionCost.None;

    public static UsageLimit GetUsageLimit(CardType type, UsageLimit chosen) =>
        CanChooseUsageLimit(type) ? chosen
        : type == CardType.Consumable ? UsageLimit.SingleTime
        : UsageLimit.Unlimited;
}