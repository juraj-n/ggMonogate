using MonogateApp.Shared.Enums;

namespace MonogateApp.Api.Data.Entities;

public class WeaponCard : Card
{
    public WeaponType? WeaponType { get; set; }
    public WeaponRange? WeaponRange { get; set; }
    public required string OnHitBonus { get; set; }
    public int? RangeMeters { get; set; }
    public int? MaxRangeMeters { get; set; }
}