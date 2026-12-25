using MonogateApp.Shared.Enums;

namespace MonogateApp.Api.Data.Entities;

public class Character
{
    public int Id { get; set; }
    public int OwnerUserId { get; set; }
    public AppUser? Owner { get; set; }
    public required string Name { get; set; }
    public Race Race { get; set; }
    public int Level { get; set; } = 1;
    public string? ImagePath { get; set; }

    public WeaponType MeleeProficiency { get; set; }
    public WeaponType RangedProficiency { get; set; }
    public ArmorType ArmorProficiency { get; set; }
    public bool HasShieldProficiency { get; set; }
    public List<Language> Languages { get; set; } = [];

    public int MaxHp { get; set; }
    public int CurrentHp { get; set; }
    public int TemporaryHp { get; set; }
    public int ShieldHp { get; set; }
    public required string HitDice { get; set; }
    public int SpeedMeters { get; set; }
    public int CurrentMana { get; set; }
    public int Credits { get; set; }

    public int Strength { get; set; }
    public int Agility { get; set; }
    public int Wisdom { get; set; }
    public int Charisma { get; set; }

    public List<CharacterCard> Cards { get; set; } = [];

    public DateTime CreatedAt { get; set; }
}