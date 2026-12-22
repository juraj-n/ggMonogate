namespace MonogateApp.Api.Data.Entities;

public class SpellCard : Card
{
    public int ManaCost { get; set; }
    public int CastingTimeRounds { get; set; } = 1;
    public int DurationRounds { get; set; } // 0 = instant
    public string? OnHitBonus { get; set; }
    public string? RangeText { get; set; }
}