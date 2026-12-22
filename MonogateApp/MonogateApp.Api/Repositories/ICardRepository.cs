using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public interface ICardRepository
{
    Task<List<Card>> GetByIdsAsync(IReadOnlyCollection<int> ids);
}