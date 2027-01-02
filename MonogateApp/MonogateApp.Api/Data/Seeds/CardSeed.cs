using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;
using MonogateApp.Shared.Constants;
using MonogateApp.Shared.Enums;

namespace MonogateApp.Api.Data.Seeds;

public static class CardSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        SeedTraitCards(modelBuilder);
        SeedArmorCards(modelBuilder);
        SeedWeaponCards(modelBuilder);
        SeedSpellCards(modelBuilder);
        SeedConsumableCards(modelBuilder);
    }

    private static void SeedTraitCards(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TraitCard>().HasData(
            new TraitCard
            {
                Id = CardIds.Darkvision,
                Name = "Darkvision",
                Description = "You can see in the dark as if it were dim light, in shades of gray."
            },
            new TraitCard
            {
                Id = CardIds.ClearMind,
                Name = "Clear Mind",
                Description = "You have advantage against charm or sleep magic."
            },
            new TraitCard
            {
                Id = CardIds.SecondWind,
                Name = "Second Wind",
                Description = "Regain 1d6 + level HP.",
                ActionCost = ActionCost.BonusAction,
                UsageLimit = UsageLimit.ShortRest
            },
            new TraitCard
            {
                Id = CardIds.Venomproof,
                Name = "Venomproof",
                Description = "Toxins and venoms hold no power over you. You have advantage against poison effects."
            });
    }

    private static void SeedArmorCards(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ArmorCard>().HasData(
            new ArmorCard
            {
                Id = CardIds.LeatherArmor,
                Name = "Leather Armor",
                ArmorType = ArmorType.Light,
                ArmorClassModifier = "+2",
                Description = "Leather"
            },
            new ArmorCard
            {
                Id = CardIds.ScaleMailArmor,
                Name = "Scale Mail Armor",
                ArmorType = ArmorType.Medium,
                ArmorClassModifier = "+4",
                Description = "Metals"
            },
            new ArmorCard
            {
                Id = CardIds.PlateArmor,
                Name = "Plate Armor",
                ArmorType = ArmorType.Heavy,
                ArmorClassModifier = "+6",
                Description = "Metals"
            });
    }

    private static void SeedWeaponCards(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WeaponCard>().HasData(
            new WeaponCard
            {
                Id = CardIds.ShortSword,
                Name = "Short Sword",
                Description = "Deals 1d6 slashing damage.",
                ActionCost = ActionCost.Action,
                WeaponType = WeaponType.Simple,
                WeaponRange = WeaponRange.Melee,
                OnHitBonus = "STR; +1"
            },
            new WeaponCard
            {
                Id = CardIds.ShortBow,
                Name = "Short Bow",
                Description = "Deals 1d6 piercing damage.",
                ActionCost = ActionCost.Action,
                WeaponType = WeaponType.Simple,
                WeaponRange = WeaponRange.Ranged,
                OnHitBonus = "AGL; +1",
                RangeMeters = 5,
                MaxRangeMeters = 10
            },
            new WeaponCard
            {
                Id = CardIds.WoodenWand,
                Name = "Wooden Wand",
                Description = "Wielding this wand adds its On-Hit Bonus to casting spells.",
                OnHitBonus = "+1",
                ImagePath = "images/cards/wooden_wand.png"
            });
    }

    private static void SeedSpellCards(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SpellCard>().HasData(
            new SpellCard
            {
                Id = CardIds.FireBolt,
                Name = "Fire Bolt",
                Description = "Deals 2d6 fire damage.",
                ActionCost = ActionCost.Action,
                ManaCost = 1,
                OnHitBonus = "WIS"
            },
            new SpellCard
            {
                Id = CardIds.DetectMagic,
                Name = "Detect Magic",
                Description = "Ritual. If it succeeds, you sense magic around you.",
                ActionCost = ActionCost.Action,
                ManaCost = 0,
                CastingTimeRounds = 20,
                DurationRounds = 300
            });
    }

    private static void SeedConsumableCards(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsumableCard>().HasData(
            new ConsumableCard
            {
                Id = CardIds.SmallHealthPotion,
                Name = "Small Health Potion",
                Description = "Heals 1d4 + level HP.",
                ActionCost = ActionCost.BonusAction,
                UsageLimit = UsageLimit.SingleTime
            },
            new ConsumableCard
            {
                Id = CardIds.MediumHealthPotion,
                Name = "Medium Health Potion",
                Description = "Heals 1d6 + level HP.",
                ActionCost = ActionCost.BonusAction,
                UsageLimit = UsageLimit.SingleTime
            });
    }
}