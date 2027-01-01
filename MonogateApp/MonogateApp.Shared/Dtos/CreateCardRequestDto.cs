using System.ComponentModel.DataAnnotations;
using MonogateApp.Shared.Enums;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Shared.Dtos;

public class CreateCardRequestDto
{
    [EnumDataType(typeof(CardType))]
    public CardType Type { get; set; }

    [Required, StringLength(CardRules.NameMaxLength)]
    public string Name { get; set; } = string.Empty;

    [StringLength(CardRules.DescriptionMaxLength)]
    public string? Description { get; set; } = string.Empty;

    [EnumDataType(typeof(ActionCost))]
    public ActionCost ActionCost { get; set; }
    [EnumDataType(typeof(UsageLimit))]
    public UsageLimit UsageLimit { get; set; }

    [EnumDataType(typeof(ArmorType))]
    public ArmorType ArmorType { get; set; }

    [Range(0, CardRules.MaxArmorClassModifier)]
    public int ArmorClassModifier { get; set; }

    [StringLength(CardRules.MaterialMaxLength)]
    public string? Material { get; set; }

    [EnumDataType(typeof(WeaponType))]
    public WeaponType WeaponType { get; set; }
    [EnumDataType(typeof(WeaponRange))]
    public WeaponRange WeaponRange { get; set; }

    [Range(1, CardRules.MaxRangeMeters)]
    public int? RangeMeters { get; set; }

    [Range(1, CardRules.MaxRangeMeters)]
    public int? MaxRangeMeters { get; set; }

    [StringLength(CardRules.OnHitBonusMaxLength)]
    public string? OnHitBonus { get; set; }

    [Range(0, CardRules.MaxManaCost)]
    public int ManaCost { get; set; }

    [Range(1, CardRules.MaxCastingTimeRounds)]
    public int CastingTimeRounds { get; set; } = 1;

    [Range(0, CardRules.MaxDurationRounds)]
    public int DurationRounds { get; set; }
}