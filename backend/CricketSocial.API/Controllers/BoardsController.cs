using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class BoardsController : ControllerBase
{
    private readonly IBoardService _boardService;
    public BoardsController(IBoardService boardService) => _boardService = boardService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>POST /api/v1/boards — Replaces msgType 39 (CREATE_BOARD_PROFILE)</summary>
    [HttpPost]
    public async Task<ActionResult<BoardDto>> Create(CreateBoardRequest request)
    {
        var result = await _boardService.CreateAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>GET /api/v1/boards/{id} — Replaces msgType 40 (GET_BOARD_DETAILS)</summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<BoardDto>> GetById(Guid id)
    {
        var result = await _boardService.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    /// <summary>GET /api/v1/boards/mine — Replaces msgType 41 (GET_BOARD_LIST_BY_USERID)</summary>
    [HttpGet("mine")]
    public async Task<ActionResult<PagedResponse<BoardDto>>> GetMyBoards([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _boardService.GetByOwnerAsync(UserId, page, pageSize));
    }

    /// <summary>GET /api/v1/boards?query=&type= — Search/list boards</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResponse<BoardDto>>> Search([FromQuery] string? query, [FromQuery] string? type, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _boardService.SearchAsync(query, type, page, pageSize));
    }

    /// <summary>PUT /api/v1/boards/{id} — Replaces msgType 68 (UPDATE_BOARD)</summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BoardDto>> Update(Guid id, UpdateBoardRequest request)
    {
        return Ok(await _boardService.UpdateAsync(id, UserId, request));
    }

    /// <summary>DELETE /api/v1/boards/{id} — Soft delete</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _boardService.DeleteAsync(id, UserId);
        return NoContent();
    }

    /// <summary>POST /api/v1/boards/{id}/fans — Replaces msgType 44 (ADD_FAN)</summary>
    [HttpPost("{id:guid}/fans")]
    public async Task<IActionResult> AddFan(Guid id)
    {
        await _boardService.AddFanAsync(id, UserId);
        return Ok(new { message = "Fan added." });
    }

    /// <summary>DELETE /api/v1/boards/{id}/fans — Replaces msgType 52 (REMOVE_FAN)</summary>
    [HttpDelete("{id:guid}/fans")]
    public async Task<IActionResult> RemoveFan(Guid id)
    {
        await _boardService.RemoveFanAsync(id, UserId);
        return NoContent();
    }
}
