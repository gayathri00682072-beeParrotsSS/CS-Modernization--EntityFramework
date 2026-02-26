using CricketSocial.API.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CricketSocial.API.Data.Context;

public class CricketSocialDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public CricketSocialDbContext(DbContextOptions<CricketSocialDbContext> options) : base(options) { }

    public DbSet<Board> Boards => Set<Board>();
    public DbSet<Roster> Rosters => Set<Roster>();
    public DbSet<RosterMember> RosterMembers => Set<RosterMember>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<MatchSchedule> MatchSchedules => Set<MatchSchedule>();
    public DbSet<Ground> Grounds => Set<Ground>();
    public DbSet<Scorecard> Scorecards => Set<Scorecard>();
    public DbSet<InningsScore> InningsScores => Set<InningsScore>();
    public DbSet<BattingEntry> BattingEntries => Set<BattingEntry>();
    public DbSet<BowlingEntry> BowlingEntries => Set<BowlingEntry>();
    public DbSet<BallByBall> BallByBallEntries => Set<BallByBall>();
    public DbSet<Feed> Feeds => Set<Feed>();
    public DbSet<FeedComment> FeedComments => Set<FeedComment>();
    public DbSet<FeedLike> FeedLikes => Set<FeedLike>();
    public DbSet<BuddyRelation> BuddyRelations => Set<BuddyRelation>();
    public DbSet<BoardFan> BoardFans => Set<BoardFan>();
    public DbSet<BoardDirector> BoardDirectors => Set<BoardDirector>();
    public DbSet<BoardSponsor> BoardSponsors => Set<BoardSponsor>();
    public DbSet<PlayerStatistic> PlayerStatistics => Set<PlayerStatistic>();
    public DbSet<PointsTable> PointsTables => Set<PointsTable>();
    public DbSet<Umpire> Umpires => Set<Umpire>();
    public DbSet<LeagueApplication> LeagueApplications => Set<LeagueApplication>();
    public DbSet<BoardInfo> BoardInfos => Set<BoardInfo>();
    public DbSet<BoardEvent> BoardEvents => Set<BoardEvent>();
    public DbSet<BoardFeed> BoardFeeds => Set<BoardFeed>();
    public DbSet<BoardFeedComment> BoardFeedComments => Set<BoardFeedComment>();
    public DbSet<BoardFeedLike> BoardFeedLikes => Set<BoardFeedLike>();
    public DbSet<BoardFollowing> BoardFollowings => Set<BoardFollowing>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<WaiverReport> WaiverReports => Set<WaiverReport>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Board
        builder.Entity<Board>(e =>
        {
            e.HasOne(b => b.Owner).WithMany(u => u.OwnedBoards).HasForeignKey(b => b.OwnerId);
            e.HasIndex(b => b.OwnerId);
            e.HasIndex(b => b.BoardType);
        });

        // Roster
        builder.Entity<Roster>(e =>
        {
            e.HasOne(r => r.Board).WithMany(b => b.Rosters).HasForeignKey(r => r.BoardId);
        });

        builder.Entity<RosterMember>(e =>
        {
            e.HasOne(rm => rm.Roster).WithMany(r => r.Members).HasForeignKey(rm => rm.RosterId);
            e.HasOne(rm => rm.User).WithMany(u => u.RosterMemberships).HasForeignKey(rm => rm.UserId);
            e.HasIndex(rm => new { rm.RosterId, rm.UserId }).IsUnique();
        });

        // Tournament & Matches
        builder.Entity<Tournament>(e =>
        {
            e.HasOne(t => t.Board).WithMany(b => b.Tournaments).HasForeignKey(t => t.BoardId);
        });

        builder.Entity<MatchSchedule>(e =>
        {
            e.HasOne(m => m.Tournament).WithMany(t => t.Matches).HasForeignKey(m => m.TournamentId);
            e.HasOne(m => m.HomeTeam).WithMany().HasForeignKey(m => m.HomeTeamId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.AwayTeam).WithMany().HasForeignKey(m => m.AwayTeamId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Ground).WithMany().HasForeignKey(m => m.GroundId);
            e.HasIndex(m => m.ScheduledAt);
        });

        // Scorecard
        builder.Entity<Scorecard>(e =>
        {
            e.HasOne(s => s.Match).WithOne(m => m.Scorecard).HasForeignKey<Scorecard>(s => s.MatchId);
        });

        builder.Entity<InningsScore>(e =>
        {
            e.HasOne(i => i.Scorecard).WithMany(s => s.Innings).HasForeignKey(i => i.ScorecardId);
        });

        builder.Entity<BattingEntry>(e =>
        {
            e.HasOne(b => b.Innings).WithMany(i => i.BattingEntries).HasForeignKey(b => b.InningsId);
            e.HasOne(b => b.Batsman).WithMany().HasForeignKey(b => b.BatsmanId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<BowlingEntry>(e =>
        {
            e.HasOne(b => b.Innings).WithMany(i => i.BowlingEntries).HasForeignKey(b => b.InningsId);
            e.HasOne(b => b.Bowler).WithMany().HasForeignKey(b => b.BowlerId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<BallByBall>(e =>
        {
            e.HasOne(b => b.Innings).WithMany(i => i.BallByBall).HasForeignKey(b => b.InningsId);
            e.HasIndex(b => new { b.InningsId, b.OverNumber, b.BallNumber });
        });

        // Social
        builder.Entity<Feed>(e =>
        {
            e.HasOne(f => f.User).WithMany(u => u.Feeds).HasForeignKey(f => f.UserId);
            e.HasMany(f => f.Likes).WithOne(l => l.Feed).HasForeignKey(l => l.FeedId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(f => f.CreatedAt);
        });

        builder.Entity<FeedComment>(e =>
        {
            e.HasOne(c => c.Feed).WithMany(f => f.Comments).HasForeignKey(c => c.FeedId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId);
        });

        builder.Entity<FeedLike>(e =>
        {
            e.HasOne(l => l.Feed).WithMany(f => f.Likes).HasForeignKey(l => l.FeedId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId);
            e.HasIndex(l => new { l.FeedId, l.UserId }).IsUnique();
        });

        builder.Entity<BuddyRelation>(e =>
        {
            e.HasOne(b => b.Requester).WithMany(u => u.Buddies).HasForeignKey(b => b.RequesterId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Receiver).WithMany().HasForeignKey(b => b.ReceiverId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(b => new { b.RequesterId, b.ReceiverId }).IsUnique();
        });

        builder.Entity<BoardFan>(e =>
        {
            e.HasIndex(bf => new { bf.BoardId, bf.UserId }).IsUnique();
        });

        // Player Stats
        builder.Entity<PlayerStatistic>(e =>
        {
            e.HasOne(ps => ps.User).WithMany(u => u.Statistics).HasForeignKey(ps => ps.UserId);
            e.HasIndex(ps => ps.UserId).IsUnique();
        });

        // Points Table
        builder.Entity<PointsTable>(e =>
        {
            e.HasOne(pt => pt.Tournament).WithMany(t => t.PointsTable).HasForeignKey(pt => pt.TournamentId);
            e.HasIndex(pt => new { pt.TournamentId, pt.TeamId }).IsUnique();
        });

        // Board Info
        builder.Entity<BoardInfo>(e =>
        {
            e.HasOne(bi => bi.Board).WithOne(b => b.BoardInfo).HasForeignKey<BoardInfo>(bi => bi.BoardId);
        });

        // Board Events
        builder.Entity<BoardEvent>(e =>
        {
            e.HasOne(be => be.Board).WithMany(b => b.Events).HasForeignKey(be => be.BoardId);
            e.HasIndex(be => be.EventDate);
        });

        // Board Feed (Pitch)
        builder.Entity<BoardFeed>(e =>
        {
            e.HasOne(bf => bf.Board).WithMany(b => b.BoardFeeds).HasForeignKey(bf => bf.BoardId);
            e.HasOne(bf => bf.User).WithMany().HasForeignKey(bf => bf.UserId);
            e.HasMany(bf => bf.Likes).WithOne(l => l.BoardFeed).HasForeignKey(l => l.BoardFeedId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(bf => bf.CreatedAt);
        });

        builder.Entity<BoardFeedComment>(e =>
        {
            e.HasOne(c => c.BoardFeed).WithMany(bf => bf.Comments).HasForeignKey(c => c.BoardFeedId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId);
        });

        builder.Entity<BoardFeedLike>(e =>
        {
            e.HasOne(l => l.BoardFeed).WithMany(bf => bf.Likes).HasForeignKey(l => l.BoardFeedId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId);
            e.HasIndex(l => new { l.BoardFeedId, l.UserId }).IsUnique();
        });

        // Board Following (Fan-Of)
        builder.Entity<BoardFollowing>(e =>
        {
            e.HasOne(bf => bf.Board).WithMany().HasForeignKey(bf => bf.BoardId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(bf => bf.FollowedBoard).WithMany().HasForeignKey(bf => bf.FollowedBoardId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(bf => new { bf.BoardId, bf.FollowedBoardId }).IsUnique();
        });

        // Invoice
        builder.Entity<Invoice>(e =>
        {
            e.HasOne(i => i.Board).WithMany().HasForeignKey(i => i.BoardId);
            e.HasOne(i => i.Tournament).WithMany().HasForeignKey(i => i.TournamentId);
            e.HasOne(i => i.Team).WithMany().HasForeignKey(i => i.TeamId);
            e.HasIndex(i => i.InvoiceNumber).IsUnique();
        });

        // Waiver Report
        builder.Entity<WaiverReport>(e =>
        {
            e.HasOne(w => w.Tournament).WithMany().HasForeignKey(w => w.TournamentId);
            e.HasOne(w => w.Team).WithMany().HasForeignKey(w => w.TeamId);
            e.HasOne(w => w.Player).WithMany().HasForeignKey(w => w.PlayerId);
        });
    }
}
