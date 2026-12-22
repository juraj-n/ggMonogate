using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Dtos;

public record CardDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public CardType Type { get; init; }
    public ActionCost ActionCost { get; init; }
    public UsageLimit UsageLimit { get; init; }
    public string? ImagePath { get; init; }

    public WeaponType? WeaponType { get; init; }
    public WeaponRange? WeaponRange { get; init; }
    public int? RangeMeters { get; init; }
    public int? MaxRangeMeters { get; init; }
    public ArmorType? ArmorType { get; init; }
    public string? Material { get; init; }
    public int? ArmorClassModifier { get; init; }
    public int? ManaCost { get; init; }
    public int? CastingTimeRounds { get; init; }
    public int? DurationRounds { get; init; }
    public string? RangeText { get; init; }
    public string? OnHitBonus { get; init; }
}