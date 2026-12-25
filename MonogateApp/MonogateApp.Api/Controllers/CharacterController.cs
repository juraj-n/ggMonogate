using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using MonogateApp.Api.Services;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Controllers;

[ApiController]
[Route("api/characters")]
public class CharacterController(ICharacterService characterService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateCharacterRequestDto request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await characterService.CreateAsync(request, userId);
        return result.Error is null ? Ok(result.CharacterId) : BadRequest(result.Error);
    }

    [HttpPost("{id:int}/image")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return await characterService.SetImageAsync(id, userId, file) switch
        {
            UploadImageResult.Success => NoContent(),
            UploadImageResult.CharacterNotFound => NotFound(),
            UploadImageResult.InvalidPicture => BadRequest("The picture is not a valid PNG or JPG."),
            _ => StatusCode(StatusCodes.Status500InternalServerError, "The picture could not be saved.")
        };
    }

    [HttpGet]
    public async Task<ActionResult<List<CharacterSummaryDto>>> GetOwn()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await characterService.GetOwnAsync(userId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CharacterDetailsDto>> GetDetails(int id)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var character = await characterService.GetDetailsAsync(id, userId);
        return character is null ? NotFound() : Ok(character);
    }

    private bool TryGetUserId(out int userId)
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(JwtRegisteredClaimNames.Sub);
        return int.TryParse(claim?.Value, out userId);
    }
}