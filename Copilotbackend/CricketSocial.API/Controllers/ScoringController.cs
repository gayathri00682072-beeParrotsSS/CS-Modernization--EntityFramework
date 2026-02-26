using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ScoringController : ControllerBase
{
    private readonly IScoringService _scoringService;
    public ScoringController(IScoringService scoringService) => _scoringService = scoringService;

    /// <summary>GET /api/v1/scoring/{matchId} — Replaces msgType 327 (SCORECARD)</summary>
    [HttpGet("{matchId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ScorecardDto>> GetScorecard(Guid matchId)
    {
        var result = await _scoringService.GetScorecardAsync(matchId);
        return result == null ? NotFound() : Ok(result);
    }

    /// <summary>POST /api/v1/scoring/{matchId} — Replaces msgType 242 (MANUAL_ENTER_SCORE_CARD)</summary>
    [HttpPost("{matchId:guid}")]
    public async Task<ActionResult<ScorecardDto>> CreateScorecard(Guid matchId, [FromBody] CreateScorecardRequest req)
    {
        var result = await _scoringService.CreateScorecardAsync(matchId, req.TossWonBy, req.TossDecision);
        return Created("", result);
    }

    /// <summary>POST /api/v1/scoring/{scorecardId}/innings — Create innings with batting/bowling teams</summary>
    [HttpPost("{scorecardId:guid}/innings")]
    public async Task<ActionResult<ScorecardDto>> CreateInnings(Guid scorecardId, [FromBody] CreateInningsRequest req)
    {
        var result = await _scoringService.CreateInningsAsync(scorecardId, req);
        return Ok(result);
    }

    /// <summary>POST /api/v1/scoring/{matchId}/ball — Live ball update (also sent via SignalR)</summary>
    [HttpPost("{matchId:guid}/ball")]
    public async Task<ActionResult<LiveScoreDto>> RecordBall(Guid matchId, BallUpdateDto ball)
    {
        var result = await _scoringService.RecordBallAsync(ball with { MatchId = matchId });
        return Ok(result);
    }

    /// <summary>PUT /api/v1/scoring/{scorecardId}/lock — Replaces msgType 275 (LOCK_SCORECARD)</summary>
    [HttpPut("{scorecardId:guid}/lock")]
    public async Task<IActionResult> LockScorecard(Guid scorecardId)
    {
        await _scoringService.LockScorecardAsync(scorecardId);
        return Ok(new { message = "Scorecard locked." });
    }

    /// <summary>PUT /api/v1/scoring/{scorecardId}/unlock — Replaces msgType 278 (SCORECARD_UNLOCK_VIA_MAIL) with real verification</summary>
    [HttpPut("{scorecardId:guid}/unlock")]
    public async Task<IActionResult> UnlockScorecard(Guid scorecardId, [FromBody] UnlockScorecardRequest request)
    {
        var result = await _scoringService.UnlockScorecardAsync(scorecardId, request);
        return Ok(result);
    }
}

public record CreateScorecardRequest(string TossWonBy, string TossDecision);
