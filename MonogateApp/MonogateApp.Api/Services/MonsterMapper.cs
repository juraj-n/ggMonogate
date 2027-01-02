using MonogateApp.Api.Data.Entities;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public static class MonsterMapper
{
    public static MonsterSummaryDto ToSummaryDto(Monster monster) => new()
    {
        Id = monster.Id,
        Name = monster.Name,
        Type = monster.Type,
        ImagePath = monster.ImagePath
    };

    public static MonsterDetailsDto ToDetailsDto(Monster monster) => new()
    {
        Id = monster.Id,
        Name = monster.Name,
        Type = monster.Type,
        ImagePath = monster.ImagePath,
        MaxHp = monster.MaxHp,
        ArmorClass = monster.ArmorClass,
        Speed = monster.Speed,
        Strength = monster.Strength,
        Agility = monster.Agility,
        Wisdom = monster.Wisdom,
        Charisma = monster.Charisma,
        Cards = [.. monster.Cards
            .Select(monsterCard => CardMapper.ToDto(monsterCard.Card!))
            .OrderBy(card => card.Name)]
    };
}