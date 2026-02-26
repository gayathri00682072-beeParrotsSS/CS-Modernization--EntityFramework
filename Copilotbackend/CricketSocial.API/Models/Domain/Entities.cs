using Microsoft.AspNetCore.Identity;

namespace CricketSocial.API.Models.Domain;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? ZipCode { get; set; }
    public string? BattingStyle { get; set; }
    public string? BowlingStyle { get; set; }
    public string? PlayerRole { get; set; }
    public bool IsVerified { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Board> OwnedBoards { get; set; } = new List<Board>();
    public ICollection<RosterMember> RosterMemberships { get; set; } = new List<RosterMember>();
    public ICollection<BuddyRelation> Buddies { get; set; } = new List<BuddyRelation>();
    public ICollection<Feed> Feeds { get; set; } = new List<Feed>();
    public ICollection<PlayerStatistic> Statistics { get; set; } = new List<PlayerStatistic>();
}

public class Board
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string BoardType { get; set; } = string.Empty; // "Team" or "League"
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public Guid OwnerId { get; set; }
    public ApplicationUser Owner { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Roster> Rosters { get; set; } = new List<Roster>();
    public ICollection<Tournament> Tournaments { get; set; } = new List<Tournament>();
    public ICollection<BoardFan> Fans { get; set; } = new List<BoardFan>();
    public ICollection<BoardDirector> Directors { get; set; } = new List<BoardDirector>();
    public ICollection<BoardSponsor> Sponsors { get; set; } = new List<BoardSponsor>();
    public ICollection<BoardEvent> Events { get; set; } = new List<BoardEvent>();
    public ICollection<BoardFeed> BoardFeeds { get; set; } = new List<BoardFeed>();
    public BoardInfo? BoardInfo { get; set; }
}

public class Roster
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RosterMember> Members { get; set; } = new List<RosterMember>();
}

public class RosterMember
{
    public Guid Id { get; set; }
    public Guid RosterId { get; set; }
    public Roster Roster { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public string Role { get; set; } = "Player"; // Captain, ViceCaptain, Player
    public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

public class Tournament
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public string? Format { get; set; } // T20, ODI, Test
    public int? OversPerInning { get; set; }
    public int? MaxPlayersPerTeam { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Upcoming";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MatchSchedule> Matches { get; set; } = new List<MatchSchedule>();
    public ICollection<PointsTable> PointsTable { get; set; } = new List<PointsTable>();
}

public class MatchSchedule
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public Guid HomeTeamId { get; set; }
    public Roster HomeTeam { get; set; } = null!;
    public Guid AwayTeamId { get; set; }
    public Roster AwayTeam { get; set; } = null!;
    public Guid? GroundId { get; set; }
    public Ground? Ground { get; set; }
    public Guid? UmpireId { get; set; }
    public Guid? ScorerId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Status { get; set; } = "Scheduled"; // Scheduled, Live, Completed, Cancelled
    public string? Result { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Scorecard? Scorecard { get; set; }
}

public class Ground
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Scorecard
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public MatchSchedule Match { get; set; } = null!;
    public string? TossWonBy { get; set; }
    public string? TossDecision { get; set; }
    public bool IsLocked { get; set; }
    public string Status { get; set; } = "InProgress"; // InProgress, Completed
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InningsScore> Innings { get; set; } = new List<InningsScore>();
}

public class InningsScore
{
    public Guid Id { get; set; }
    public Guid ScorecardId { get; set; }
    public Scorecard Scorecard { get; set; } = null!;
    public int InningsNumber { get; set; }
    public Guid BattingTeamId { get; set; }
    public Guid BowlingTeamId { get; set; }
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public double TotalOvers { get; set; }
    public int Extras { get; set; }

    public ICollection<BattingEntry> BattingEntries { get; set; } = new List<BattingEntry>();
    public ICollection<BowlingEntry> BowlingEntries { get; set; } = new List<BowlingEntry>();
    public ICollection<BallByBall> BallByBall { get; set; } = new List<BallByBall>();
}

public class BattingEntry
{
    public Guid Id { get; set; }
    public Guid InningsId { get; set; }
    public InningsScore Innings { get; set; } = null!;
    public Guid BatsmanId { get; set; }
    public ApplicationUser Batsman { get; set; } = null!;
    public int RunsScored { get; set; }
    public int BallsFaced { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public string? DismissalType { get; set; }
    public Guid? BowlerId { get; set; }
    public Guid? FielderId { get; set; }
    public int BattingPosition { get; set; }
}

public class BowlingEntry
{
    public Guid Id { get; set; }
    public Guid InningsId { get; set; }
    public InningsScore Innings { get; set; } = null!;
    public Guid BowlerId { get; set; }
    public ApplicationUser Bowler { get; set; } = null!;
    public double Overs { get; set; }
    public int Maidens { get; set; }
    public int RunsConceded { get; set; }
    public int Wickets { get; set; }
    public int Wides { get; set; }
    public int NoBalls { get; set; }
}

public class BallByBall
{
    public Guid Id { get; set; }
    public Guid InningsId { get; set; }
    public InningsScore Innings { get; set; } = null!;
    public int OverNumber { get; set; }
    public int BallNumber { get; set; }
    public Guid BatsmanId { get; set; }
    public Guid BowlerId { get; set; }
    public int Runs { get; set; }
    public string? ExtraType { get; set; } // Wide, NoBall, Bye, LegBye
    public int ExtraRuns { get; set; }
    public bool IsWicket { get; set; }
    public string? WicketType { get; set; }
    public string? Commentary { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class Feed
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public string? Content { get; set; }
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
    public int SharesCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<FeedComment> Comments { get; set; } = new List<FeedComment>();
    public ICollection<FeedLike> Likes { get; set; } = new List<FeedLike>();
}

public class FeedComment
{
    public Guid Id { get; set; }
    public Guid FeedId { get; set; }
    public Feed Feed { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class FeedLike
{
    public Guid Id { get; set; }
    public Guid FeedId { get; set; }
    public Feed Feed { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BuddyRelation
{
    public Guid Id { get; set; }
    public Guid RequesterId { get; set; }
    public ApplicationUser Requester { get; set; } = null!;
    public Guid ReceiverId { get; set; }
    public ApplicationUser Receiver { get; set; } = null!;
    public string Status { get; set; } = "Pending"; // Pending, Accepted, Declined
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BoardFan
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BoardDirector
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? ImageUrl { get; set; }
}

public class BoardSponsor
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? WebsiteUrl { get; set; }
}

public class PlayerStatistic
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public int TotalMatches { get; set; }
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public int Centuries { get; set; }
    public int HalfCenturies { get; set; }
    public int FiveWicketHauls { get; set; }
    public double? BattingAverage { get; set; }
    public double? BowlingAverage { get; set; }
    public double? StrikeRate { get; set; }
    public double? EconomyRate { get; set; }
    public int HighestScore { get; set; }
    public string? BestBowling { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}

public class PointsTable
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public Guid TeamId { get; set; }
    public Roster Team { get; set; } = null!;
    public int Played { get; set; }
    public int Won { get; set; }
    public int Lost { get; set; }
    public int Tied { get; set; }
    public int NoResult { get; set; }
    public int Points { get; set; }
    public double NetRunRate { get; set; }
}

public class Umpire
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string? ContactNumber { get; set; }
    public string? City { get; set; }
    public double Rating { get; set; }
    public int TotalMatches { get; set; }
    public Guid CreatedByBoardId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class LeagueApplication
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public Guid TeamId { get; set; }
    public Roster Team { get; set; } = null!;
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    public decimal? PaymentAmount { get; set; }
    public string? PaymentStatus { get; set; }
    public bool WaiverSigned { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}

public class BoardInfo
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public string? AboutOrganization { get; set; }
    public string? History { get; set; }
    public string? RulesAndRegulations { get; set; }
    public string? AwardsAndHonors { get; set; }
    public string? FAQ { get; set; }
}

public class BoardEvent
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateTime EventDate { get; set; }
    public string EventType { get; set; } = "Fixture"; // Fixture, Social, Meeting, Practice
    public string Status { get; set; } = "Upcoming"; // Upcoming, InProgress, Completed, Cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BoardFeed
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public string? Content { get; set; }
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BoardFeedComment> Comments { get; set; } = new List<BoardFeedComment>();
    public ICollection<BoardFeedLike> Likes { get; set; } = new List<BoardFeedLike>();
}

public class BoardFeedComment
{
    public Guid Id { get; set; }
    public Guid BoardFeedId { get; set; }
    public BoardFeed BoardFeed { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BoardFeedLike
{
    public Guid Id { get; set; }
    public Guid BoardFeedId { get; set; }
    public BoardFeed BoardFeed { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BoardFollowing
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public Guid FollowedBoardId { get; set; }
    public Board FollowedBoard { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Invoice
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public Guid? TournamentId { get; set; }
    public Tournament? Tournament { get; set; }
    public Guid? TeamId { get; set; }
    public Roster? Team { get; set; }
    public decimal Amount { get; set; }
    public decimal? PaidAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Paid, Partial, Overdue, Cancelled
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class WaiverReport
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public Guid TeamId { get; set; }
    public Roster Team { get; set; } = null!;
    public Guid PlayerId { get; set; }
    public ApplicationUser Player { get; set; } = null!;
    public bool WaiverSigned { get; set; }
    public DateTime? SignedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
