namespace MonogateApp.Shared.Constants;

public static class StarterCards
{
    public static IReadOnlyList<int> WeaponIds { get; } = [CardIds.ShortSword, CardIds.ShortBow];
    public static IReadOnlyList<int> SpellIds { get; } = [CardIds.FireBolt, CardIds.DetectMagic];

    public static IReadOnlyList<int> Ids { get; } =
    [
        CardIds.Darkvision, CardIds.ClearMind, CardIds.SecondWind,
        CardIds.LeatherArmor, CardIds.WoodenWand,
        .. WeaponIds, .. SpellIds
    ];

    public static List<int> BuildDeck(int traitCardId, int? weaponId, IReadOnlyCollection<int> spellIds)
    {
        List<int> deck = [traitCardId, CardIds.LeatherArmor];
        if (spellIds.Count > 0)
        {
            deck.Add(CardIds.WoodenWand);
            deck.AddRange(spellIds);
        }
        else if (weaponId is int id)
        {
            deck.Add(id);
        }

        return deck;
    }
}