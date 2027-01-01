using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Validation;

public static class CardValidator
{
    // Returns null when the card is valid
    public static string? Validate(CreateCardRequestDto card)
    {
        if (string.IsNullOrWhiteSpace(card.Name))
        {
            return "Name is required.";
        }

        if (card.Type != CardType.Armor
            && card.Description?.Length > CardRules.GetDescriptionMaxLength(card.Type))
        {
            return "Description is too long.";
        }

        return card.Type switch
        {
            CardType.Armor when string.IsNullOrWhiteSpace(card.Material) => "Material is required.",
            CardType.Weapon => ValidateRange(card),
            _ => null
        };
    }

    private static string? ValidateRange(CreateCardRequestDto card)
    {
        if (card.WeaponRange == WeaponRange.Melee)
        {
            return null;
        }

        if (card.RangeMeters is null || card.MaxRangeMeters is null)
        {
            return "Ranged weapons need a range and a max range.";
        }

        return card.MaxRangeMeters < card.RangeMeters
            ? "Max range can't be smaller than range."
            : null;
    }
}