using CricketSocial.API.Data.Context;
using CricketSocial.API.Data.Repositories.Interfaces;
using CricketSocial.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CricketSocial.API.Data.Repositories.Implementations;

public class UserRepository : IUserRepository
{
    private readonly CricketSocialDbContext _db;
    public UserRepository(CricketSocialDbContext db) => _db = db;

    public async Task<ApplicationUser?> GetByIdAsync(Guid id) => await _db.Users.FindAsync(id);

    public async Task<List<ApplicationUser>> SearchAsync(string query, int page, int pageSize) =>
        await _db.Users.Where(u => u.FirstName.Contains(query) || u.LastName.Contains(query) || u.Email!.Contains(query))
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
}

public class BoardRepository : IBoardRepository
{
    private readonly CricketSocialDbContext _db;
    public BoardRepository(CricketSocialDbContext db) => _db = db;

    public async Task<Board?> GetByIdAsync(Guid id) =>
        await _db.Boards.Include(b => b.Owner).Include(b => b.Rosters).Include(b => b.Fans).FirstOrDefaultAsync(b => b.Id == id);

    public async Task<List<Board>> GetByOwnerAsync(Guid ownerId) =>
        await _db.Boards.Where(b => b.OwnerId == ownerId && b.IsActive).ToListAsync();

    public async Task AddAsync(Board board) => await _db.Boards.AddAsync(board);
    public async Task SaveAsync() => await _db.SaveChangesAsync();
}

public class RosterRepository : IRosterRepository
{
    private readonly CricketSocialDbContext _db;
    public RosterRepository(CricketSocialDbContext db) => _db = db;

    public async Task<Roster?> GetByIdWithMembersAsync(Guid id) =>
        await _db.Rosters.Include(r => r.Members).ThenInclude(m => m.User).Include(r => r.Board).FirstOrDefaultAsync(r => r.Id == id);

    public async Task<List<Roster>> GetByBoardAsync(Guid boardId) =>
        await _db.Rosters.Include(r => r.Members).Where(r => r.BoardId == boardId && r.IsActive).ToListAsync();
}

public class TournamentRepository : ITournamentRepository
{
    private readonly CricketSocialDbContext _db;
    public TournamentRepository(CricketSocialDbContext db) => _db = db;

    public async Task<Tournament?> GetByIdAsync(Guid id) =>
        await _db.Tournaments.Include(t => t.Board).Include(t => t.Matches).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<List<Tournament>> GetByBoardAsync(Guid boardId) =>
        await _db.Tournaments.Where(t => t.BoardId == boardId).OrderByDescending(t => t.CreatedAt).ToListAsync();
}

public class ScorecardRepository : IScorecardRepository
{
    private readonly CricketSocialDbContext _db;
    public ScorecardRepository(CricketSocialDbContext db) => _db = db;

    public async Task<Scorecard?> GetByMatchIdAsync(Guid matchId) =>
        await _db.Scorecards.Include(s => s.Innings).ThenInclude(i => i.BattingEntries)
            .Include(s => s.Innings).ThenInclude(i => i.BowlingEntries)
            .FirstOrDefaultAsync(s => s.MatchId == matchId);
}

public class FeedRepository : IFeedRepository
{
    private readonly CricketSocialDbContext _db;
    public FeedRepository(CricketSocialDbContext db) => _db = db;

    public async Task<List<Feed>> GetFeedForUserAsync(Guid userId, int page, int pageSize) =>
        await _db.Feeds.Include(f => f.User).Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
}
