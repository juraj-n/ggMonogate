using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public enum CreateMonsterError
{
    None,
    NoCampaign,
    NameTaken,
    InvalidCard
}

public record CreateMonsterResult(CreateMonsterError Error, int MonsterId = 0);

public interface IMonsterService
{
    // The Get methods return null if there is nothing to show
    Task<List<MonsterSummaryDto>?> GetAllAsync(int ownerUserId);
    Task<MonsterDetailsDto?> GetDetailsAsync(int monsterId, int ownerUserId);
    Task<List<CardDto>?> GetDeckOptionsAsync(int ownerUserId);
    Task<CreateMonsterResult> CreateAsync(int ownerUserId, CreateMonsterRequestDto request);
    Task<ImageUploadResult> SetImageAsync(int monsterId, int ownerUserId, IFormFile file);
}