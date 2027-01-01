using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MonogateApp.Api.Services;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Api.Controllers;

[ApiController]
[Route("api/campaigns/mine/encounters")]
public class EncounterController(IEncounterService encounterService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EncounterDto>>> GetAll()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var encounters = await encounterService.GetByOwnerAsync(userId);
        return encounters is null ? NotFound() : Ok(encounters);
    }

    [HttpPost]
    public async Task<ActionResult<EncounterDto>> Create(CreateEncounterRequestDto request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        if (request.Name.Trim().Length < EncounterRules.NameMinLength)
        {
            return BadRequest(
                $"Name must have at least {EncounterRules.NameMinLength} characters.");
        }

        var encounter = await encounterService.CreateAsync(userId, request);

        return encounter is null
            ? NotFound()
            : CreatedAtAction(nameof(GetAll), encounter);
    }

    private bool TryGetUserId(out int userId)
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(JwtRegisteredClaimNames.Sub);
        return int.TryParse(claim?.Value, out userId);
    }
}