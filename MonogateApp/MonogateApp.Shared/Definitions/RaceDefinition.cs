using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Definitions;

public record RaceDefinition
{
    public required Race Race { get; init; }
    public required WeaponType MeleeProficiency { get; init; }
    public required WeaponType RangedProficiency { get; init; }
    public required ArmorType ArmorProficiency { get; init; }
    public required bool HasShieldProficiency { get; init; }
    public required IReadOnlyList<Language> Languages { get; init; }
    public IReadOnlyList<Language> LanguageChoices { get; init; } = [];
    public IReadOnlyList<Ability> AbilityBonuses { get; init; } = [];
    public IReadOnlyList<Ability> AbilityBonusChoices { get; init; } = [];
    public required int BaseMaxHp { get; init; }
    public required int HitDieSize { get; init; }
    public required int SpeedMeters { get; init; }
    public required int TraitCardId { get; init; }
}