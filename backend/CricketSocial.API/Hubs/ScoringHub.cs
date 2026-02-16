using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CricketSocial.API.Hubs;

/// <summary>
/// SignalR Hub for real-time live scoring.
/// Replaces the polling-based approach used in the legacy JSP/AJAX frontend.
/// Clients join a match group and receive ball-by-ball updates in real time.
/// </summary>
[Authorize]
public class ScoringHub : Hub
{
    private readonly IScoringService _scoringService;

    public ScoringHub(IScoringService scoringService)
    {
        _scoringService = scoringService;
    }

    /// <summary>Join a match room to receive live score updates</summary>
    public async Task JoinMatch(Guid matchId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"match-{matchId}");
        var scorecard = await _scoringService.GetScorecardAsync(matchId);
        if (scorecard != null)
            await Clients.Caller.SendAsync("ScorecardLoaded", scorecard);
    }

    /// <summary>Leave a match room</summary>
    public async Task LeaveMatch(Guid matchId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"match-{matchId}");
    }

    /// <summary>Record a ball and broadcast to all clients watching the match</summary>
    public async Task RecordBall(BallUpdateDto ball)
    {
        var liveScore = await _scoringService.RecordBallAsync(ball);
        await Clients.Group($"match-{ball.MatchId}").SendAsync("BallUpdate", ball);
        await Clients.Group($"match-{ball.MatchId}").SendAsync("ScoreUpdate", liveScore);
    }

    /// <summary>Broadcast wicket event</summary>
    public async Task WicketFallen(Guid matchId, string batsmanName, string dismissalType, int teamScore, int wickets)
    {
        await Clients.Group($"match-{matchId}").SendAsync("WicketFallen", new
        {
            BatsmanName = batsmanName,
            DismissalType = dismissalType,
            TeamScore = teamScore,
            Wickets = wickets
        });
    }

    /// <summary>Broadcast innings break</summary>
    public async Task InningsBreak(Guid matchId, int inningsNumber, int totalRuns, int totalWickets, double totalOvers)
    {
        await Clients.Group($"match-{matchId}").SendAsync("InningsBreak", new
        {
            InningsNumber = inningsNumber,
            TotalRuns = totalRuns,
            TotalWickets = totalWickets,
            TotalOvers = totalOvers
        });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
