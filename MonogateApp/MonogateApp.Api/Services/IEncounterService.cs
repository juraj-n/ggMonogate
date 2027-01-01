using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public interface IEncounterService
{
    Task<List<EncounterDto>?> GetByOwnerAsync(int ownerUserId);

    Task<EncounterDto?> CreateAsync(int ownerUserId, CreateEncounterRequestDto request);
}