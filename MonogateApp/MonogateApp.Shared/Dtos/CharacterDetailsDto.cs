using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Dtos;

public class CharacterDetailsDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required Race Race { get; init; }
    public required int Level { get; init; }
    public string? ImagePath { get; init; }

    public required int Strength { get; init; }
    public required int Agility { get; init; }
    public required int Wisdom { get; init; }
    public required int Charisma { get; init; }

    public required int CurrentHp { get; init; }
    public required int MaxHp { get; init; }
    public required int TemporaryHp { get; init; }
    public required int ShieldHp { get; init; }
    public required string HitDice { get; init; }
    public required int CurrentMana { get; init; }
    public required int MaxMana { get; init; }
    public required int SpeedMeters { get; init; }
    public required int Credits { get; init; }

    public required WeaponType MeleeProficiency { get; init; }
    public required WeaponType RangedProficiency { get; init; }
    public required ArmorType ArmorProficiency { get; init; }
    public required bool HasShieldProficiency { get; init; }
    public required List<Language> Languages { get; init; }

    public required List<CardDto> Cards { get; init; }
}