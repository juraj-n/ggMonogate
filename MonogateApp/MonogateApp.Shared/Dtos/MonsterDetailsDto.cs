namespace MonogateApp.Shared.Dtos;

public class MonsterDetailsDto : MonsterSummaryDto
{
    public int MaxHp { get; set; }
    public int ArmorClass { get; set; }
    public int Speed { get; set; }

    public int Strength { get; set; }
    public int Agility { get; set; }
    public int Wisdom { get; set; }
    public int Charisma { get; set; }

    public required List<CardDto> Cards { get; set; }
}