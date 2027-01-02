using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public class MonsterRepository(MonogateDbContext dbContext) : IMonsterRepository
{
    public Task<List<Monster>> GetByCampaignAsync(int campaignId) =>
        Visible(campaignId)
            .AsNoTracking()
            .OrderBy(monster => monster.Name)
            .ToListAsync();

    public Task<Monster?> GetDetailsAsync(int monsterId, int campaignId) =>
        Visible(campaignId)
            .AsNoTracking()
            .Include(monster => monster.Cards)
            .ThenInclude(monsterCard => monsterCard.Card)
            .SingleOrDefaultAsync(monster => monster.Id == monsterId);

    // Only the campaign's own monsters can be changed
    public Task<Monster?> GetForUpdateAsync(int monsterId, int campaignId) =>
        dbContext.Monsters.SingleOrDefaultAsync(monster =>
            monster.Id == monsterId && monster.CampaignId == campaignId);

    public Task<List<Card>> GetDeckOptionsAsync(int campaignId) =>
        dbContext.Set<Card>()
            .AsNoTracking()
            .Where(card => card.CampaignId == null || card.CampaignId == campaignId)
            .Where(card => !(card is ArmorCard))
            .OrderBy(card => card.Name)
            .ToListAsync();

    [SuppressMessage("Performance", "CA1862", Justification = "EF Core can't translate StringComparison")]
    public Task<bool> NameExistsAsync(int campaignId, string name) =>
        Visible(campaignId).AnyAsync(monster => monster.Name.ToLower() == name.ToLower());

    public async Task AddAsync(Monster monster)
    {
        dbContext.Monsters.Add(monster);
        await dbContext.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();

    private IQueryable<Monster> Visible(int campaignId) =>
        dbContext.Monsters.Where(monster =>
            monster.CampaignId == null || monster.CampaignId == campaignId);
}