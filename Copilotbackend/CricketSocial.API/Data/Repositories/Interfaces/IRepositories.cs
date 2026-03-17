using CricketSocial.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CricketSocial.API.Data.Repositories.Interfaces;

public interface IUserRepository 
{
    Task<ApplicationUser?> GetByIdAsync(Guid id);
    Task<List<ApplicationUser>> SearchAsync(string query, int page, int pageSize);
}

public interface IBoardRepository
{
    Task<Board?> GetByIdAsync(Guid id);
    Task<List<Board>> GetByOwnerAsync(Guid ownerId);
    Task AddAsync(Board board);
    Task SaveAsync();
}

public interface IRosterRepository
{
    Task<Roster?> GetByIdWithMembersAsync(Guid id);
    Task<List<Roster>> GetByBoardAsync(Guid boardId);
}

public interface ITournamentRepository
{
    Task<Tournament?> GetByIdAsync(Guid id);
    Task<List<Tournament>> GetByBoardAsync(Guid boardId);
}

public interface IScorecardRepository
{
    Task<Scorecard?> GetByMatchIdAsync(Guid matchId);
}

public interface IFeedRepository
{
    Task<List<Feed>> GetFeedForUserAsync(Guid userId, int page, int pageSize);
}
