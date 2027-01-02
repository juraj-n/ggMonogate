using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Data.Seeds;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Api.Data;

public class MonogateDbContext(DbContextOptions<MonogateDbContext> options) : DbContext(options)
{
    private const int CardNameMaxLength = 100;
    private const int ShortTextMaxLength = 20;
    private const string CardTypeColumn = "CardType";
    private const string OnHitBonusColumn = "on_hit_bonus";

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<Encounter> Encounters => Set<Encounter>();
    public DbSet<Monster> Monsters => Set<Monster>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUsers(modelBuilder);
        ConfigureCards(modelBuilder);
        ConfigureCharacters(modelBuilder);
        ConfigureCampaigns(modelBuilder);
        ConfigureEncounters(modelBuilder);
        ConfigureMonsters(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("app_user");
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Username).HasMaxLength(UserRules.UsernameMaxLength);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("now()");
        });
    }
    private static void ConfigureCards(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Card>(card =>
        {
            card.ToTable("card");
            card.Property(card => card.Id)
                .HasIdentityOptions(startValue: CardRules.CustomCardIdStart);
            card.HasOne(card => card.Campaign)
                .WithMany()
                .HasForeignKey(card => card.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
            card.Property(c => c.Name).HasMaxLength(CardNameMaxLength);
            card.HasIndex(c => new { c.CampaignId, c.Name })
                .IsUnique()
                .AreNullsDistinct(false);
            card.Property(c => c.ActionCost).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            card.Property(c => c.UsageLimit).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            card.Property<string>(CardTypeColumn).HasMaxLength(ShortTextMaxLength);
            card.HasDiscriminator<string>(CardTypeColumn)
                .HasValue<WeaponCard>("Weapon")
                .HasValue<ArmorCard>("Armor")
                .HasValue<SpellCard>("Spell")
                .HasValue<TraitCard>("Trait")
                .HasValue<TrinketCard>("Trinket")
                .HasValue<ConsumableCard>("Consumable")
                .HasValue<LootCard>("Loot");
        });

        modelBuilder.Entity<WeaponCard>(weapon =>
        {
            weapon.Property(w => w.WeaponType).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            weapon.Property(w => w.WeaponRange).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            weapon.Property(w => w.OnHitBonus).HasColumnName(OnHitBonusColumn);
        });

        modelBuilder.Entity<ArmorCard>(armor =>
        {
            armor.Property(a => a.ArmorType).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            armor.Property(a => a.ArmorClassModifier).HasMaxLength(CardRules.ArmorClassModifierMaxLength);
        });

        modelBuilder.Entity<SpellCard>()
            .Property(s => s.OnHitBonus).HasColumnName(OnHitBonusColumn);

        CardSeed.Apply(modelBuilder);
    }
    private static void ConfigureCharacters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Character>(character =>
        {
            character.ToTable("character");
            character.Property(c => c.Name).HasMaxLength(CharacterRules.NameMaxLength);
            character.Property(c => c.Race).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            character.Property(c => c.MeleeProficiency).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            character.Property(c => c.RangedProficiency).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            character.Property(c => c.ArmorProficiency).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            character.PrimitiveCollection(c => c.Languages).ElementType().HasConversion<string>();
            character.Property(c => c.HitDice).HasMaxLength(ShortTextMaxLength);
            character.Property(c => c.CreatedAt).HasDefaultValueSql("now()");
            character.HasOne(c => c.Owner).WithMany().HasForeignKey(c => c.OwnerUserId);
        });

        modelBuilder.Entity<CharacterCard>(characterCard =>
        {
            characterCard.ToTable("character_card");
            characterCard.HasOne(cc => cc.Card).WithMany()
                .HasForeignKey(cc => cc.CardId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureCampaigns(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Campaign>(entity =>
        {
            entity.ToTable("campaign");

            entity.Property(campaign => campaign.Name)
                .HasMaxLength(CampaignRules.NameMaxLength);

            entity.Property(campaign => campaign.JoinCode)
                .HasMaxLength(CampaignRules.JoinCodeLength);

            entity.HasIndex(campaign => campaign.JoinCode)
                .IsUnique();

            entity.Property(campaign => campaign.CreatedAt)
                .HasDefaultValueSql("now()");

            entity.HasOne(campaign => campaign.Owner)
                .WithOne()
                .HasForeignKey<Campaign>(campaign => campaign.OwnerUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureEncounters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Encounter>(entity =>
        {
            entity.ToTable("encounter");

            entity.Property(encounter => encounter.Name)
                .HasMaxLength(EncounterRules.NameMaxLength);

            entity.Property(encounter => encounter.Description)
                .HasMaxLength(EncounterRules.DescriptionMaxLength);

            entity.HasOne(encounter => encounter.Campaign)
                .WithMany()
                .HasForeignKey(encounter => encounter.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureMonsters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Monster>(monster =>
        {
            monster.ToTable("monster");
            monster.Property(m => m.Id)
                .HasIdentityOptions(startValue: MonsterRules.CustomMonsterIdStart);
            monster.Property(m => m.Name).HasMaxLength(MonsterRules.NameMaxLength);
            monster.Property(m => m.Type).HasConversion<string>().HasMaxLength(ShortTextMaxLength);
            monster.HasIndex(m => new { m.CampaignId, m.Name })
                .IsUnique()
                .AreNullsDistinct(false);
            monster.HasOne(m => m.Campaign)
                .WithMany()
                .HasForeignKey(m => m.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MonsterCard>(monsterCard =>
        {
            monsterCard.ToTable("monster_card");
            monsterCard.HasOne<Monster>()
                .WithMany(monster => monster.Cards)
                .HasForeignKey(mc => mc.MonsterId)
                .OnDelete(DeleteBehavior.Cascade);
            monsterCard.HasOne(mc => mc.Card)
                .WithMany()
                .HasForeignKey(mc => mc.CardId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}