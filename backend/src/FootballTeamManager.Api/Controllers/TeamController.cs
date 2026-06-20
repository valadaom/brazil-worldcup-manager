using FootballTeamManager.Application.Teams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FootballTeamManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TeamController : ControllerBase
{
    private readonly TeamService _teamService;

    public TeamController(TeamService teamService)
    {
        _teamService = teamService;
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<ActionResult<PublicTeamLineupResponse>> GetPublic(CancellationToken cancellationToken)
    {
        var lineup = await _teamService.GetPublicConfirmedLineupAsync(cancellationToken);
        return lineup is null ? NotFound() : Ok(lineup);
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<TeamResponse>> Get(CancellationToken cancellationToken)
    {
        return Ok(await _teamService.GetTeamAsync(cancellationToken));
    }

    [Authorize]
    [HttpPost("confirm")]
    public async Task<ActionResult<TeamConfirmationResponse>> Confirm(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _teamService.ConfirmTeamAsync(cancellationToken));
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}
