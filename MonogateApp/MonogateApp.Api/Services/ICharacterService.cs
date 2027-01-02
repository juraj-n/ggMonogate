using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public interface ICharacterService
{
    Task<CreateCharacterResult> CreateAsync(CreateCharacterRequestDto request, int ownerUserId);
    Task<ImageUploadResult> SetImageAsync(int characterId, int ownerUserId, IFormFile file);
    Task<List<CharacterSummaryDto>> GetOwnAsync(int ownerUserId);
    Task<CharacterDetailsDto?> GetDetailsAsync(int id, int ownerUserId);
}