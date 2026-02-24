using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/league")]
[Authorize]
public class LeagueController : ControllerBase
{
    private readonly ILeagueService _svc;
    public LeagueController(ILeagueService svc) => _svc = svc;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ── Umpires ──
    [HttpPost("boards/{boardId:guid}/umpires")]
    public async Task<IActionResult> CreateUmpire(Guid boardId, CreateUmpireRequest req) =>
        Ok(await _svc.CreateUmpireAsync(boardId, UserId, req));

    [HttpGet("boards/{boardId:guid}/umpires")]
    public async Task<IActionResult> GetUmpires(Guid boardId) =>
        Ok(await _svc.GetUmpiresByBoardAsync(boardId));

    [HttpPut("umpires/{umpireId:guid}")]
    public async Task<IActionResult> UpdateUmpire(Guid umpireId, UpdateUmpireRequest req) =>
        Ok(await _svc.UpdateUmpireAsync(umpireId, UserId, req));

    [HttpDelete("umpires/{umpireId:guid}")]
    public async Task<IActionResult> DeleteUmpire(Guid umpireId)
    { await _svc.DeleteUmpireAsync(umpireId, UserId); return NoContent(); }

    // ── Grounds ──
    [HttpPost("grounds")]
    public async Task<IActionResult> CreateGround(CreateGroundRequest req) =>
        Ok(await _svc.CreateGroundAsync(UserId, req));

    [HttpGet("grounds")]
    [AllowAnonymous]
    public async Task<IActionResult> GetGrounds() =>
        Ok(await _svc.GetGroundsAsync());

    [HttpDelete("grounds/{groundId:guid}")]
    public async Task<IActionResult> DeleteGround(Guid groundId)
    { await _svc.DeleteGroundAsync(groundId, UserId); return NoContent(); }

    // ── Tournament Management ──
    [HttpPut("tournaments/{tournamentId:guid}")]
    public async Task<IActionResult> UpdateTournament(Guid tournamentId, CreateTournamentRequest req) =>
        Ok(await _svc.UpdateTournamentAsync(tournamentId, UserId, req));

    [HttpPost("tournaments/{tournamentId:guid}/cancel")]
    public async Task<IActionResult> CancelTournament(Guid tournamentId)
    { await _svc.CancelTournamentAsync(tournamentId, UserId); return Ok(new { message = "Tournament cancelled." }); }

    // ── Schedule ──
    [HttpGet("boards/{boardId:guid}/schedule")]
    public async Task<IActionResult> GetSchedule(Guid boardId, [FromQuery] DateTime from, [FromQuery] DateTime to) =>
        Ok(await _svc.GetScheduleByDateRangeAsync(boardId, from, to));

    [HttpPut("matches/{matchId:guid}/umpire/{umpireId:guid}")]
    public async Task<IActionResult> AssignUmpire(Guid matchId, Guid umpireId)
    { await _svc.AssignUmpireAsync(matchId, umpireId, UserId); return Ok(); }

    [HttpPut("matches/{matchId:guid}/scorer/{scorerId:guid}")]
    public async Task<IActionResult> AssignScorer(Guid matchId, Guid scorerId)
    { await _svc.AssignScorerAsync(matchId, scorerId, UserId); return Ok(); }

    [HttpPost("boards/{boardId:guid}/cancel-games")]
    public async Task<IActionResult> CancelGames(Guid boardId, [FromQuery] DateTime from, [FromQuery] DateTime to)
    { await _svc.CancelGamesByDateAsync(boardId, from, to, UserId); return Ok(new { message = "Games cancelled." }); }

    // ── Applications ──
    [HttpPost("applications")]
    public async Task<IActionResult> CreateApplication(CreateLeagueApplicationRequest req) =>
        Ok(await _svc.CreateApplicationAsync(UserId, req));

    [HttpGet("tournaments/{tournamentId:guid}/applications")]
    public async Task<IActionResult> GetApplications(Guid tournamentId) =>
        Ok(await _svc.GetApplicationsByTournamentAsync(tournamentId));

    [HttpPut("applications/{applicationId:guid}/status")]
    public async Task<IActionResult> UpdateApplicationStatus(Guid applicationId, UpdateApplicationStatusRequest req)
    { await _svc.UpdateApplicationStatusAsync(applicationId, UserId, req); return Ok(); }

    // ── Invoicing ──
    [HttpPost("boards/{boardId:guid}/invoices")]
    public async Task<IActionResult> CreateInvoice(Guid boardId, CreateInvoiceRequest req) =>
        Ok(await _svc.CreateInvoiceAsync(boardId, UserId, req));

    [HttpGet("boards/{boardId:guid}/invoices")]
    public async Task<IActionResult> GetInvoices(Guid boardId) =>
        Ok(await _svc.GetInvoicesByBoardAsync(boardId));

    [HttpPost("invoices/{invoiceId:guid}/payment")]
    public async Task<IActionResult> RecordPayment(Guid invoiceId, RecordPaymentRequest req) =>
        Ok(await _svc.RecordPaymentAsync(invoiceId, UserId, req));

    // ── Waiver Report ──
    [HttpGet("tournaments/{tournamentId:guid}/waivers")]
    public async Task<IActionResult> GetWaiverReport(Guid tournamentId) =>
        Ok(await _svc.GetWaiverReportAsync(tournamentId));
}
