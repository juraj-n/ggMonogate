using MonogateApp.Shared.Enums;

namespace MonogateApp.Api.Data.Entities;

public class Monster
{
    public int Id { get; set; }

    // null = built-in monster
    public int? CampaignId { get; set; }
    public Campaign? Campaign { get; set; }

    public required string Name { get; set; }
    public MonsterType Type { get; set; }

    public int MaxHp { get; set; }
    public int ArmorClass { get; set; }
    public int Speed { get; set; }

    public int Strength { get; set; }
    public int Agility { get; set; }
    public int Wissom { get; set; }
    public int Charisma { get; set; }

    public string? ImagePath { get; set; }

    public List<MonsterCard> Cards { get; set; } = [];
}