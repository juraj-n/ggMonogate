namespace MonogateApp.Shared.Constants;

public static class StarterCards
{
    public static IReadOnlyList<int> Ids { get; } =
    [
        CardIds.Venomproof,
        CardIds.LeatherArmor, CardIds.ScaleMailArmor, CardIds.PlateArmor,
        CardIds.ShortSword, CardIds.ShortBow,
        CardIds.FireBolt, CardIds.DetectMagic,
        CardIds.SmallHealthPotion, CardIds.MediumHealthPotion
    ];
}