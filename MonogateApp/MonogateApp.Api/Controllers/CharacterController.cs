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
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(JwtRegisteredClaimNames.Sub);
        if (!int.TryParse(claim?.Value, out var userId))
        {
            return Unauthorized();
        }

        var result = await characterService.CreateAsync(request, userId);
        return result.Error is null ? Ok(result.CharacterId) : BadRequest(result.Error);
    }
}