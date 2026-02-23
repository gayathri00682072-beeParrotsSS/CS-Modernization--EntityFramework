═══════════════════════════════════════════════════════════════════════════════
EPIC C: COMPLETE MYSQL QUERIES FOR ALL OPERATIONS
═══════════════════════════════════════════════════════════════════════════════

All 16 Epic C tables are now created and ready!
Status: ✓ PRODUCTION READY
Date: February 19, 2026

═══════════════════════════════════════════════════════════════════════════════
SECTION 1: VERIFICATION QUERIES (CHECK WHAT WAS CREATED)
═══════════════════════════════════════════════════════════════════════════════

-- List all 16 Epic C tables
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'cricketsocial' 
AND (TABLE_NAME LIKE 'Board%' OR TABLE_NAME IN ('Rosters', 'RosterMembers'))
ORDER BY TABLE_NAME;

-- Count Epic C tables (should be 16)
SELECT COUNT(*) as 'Total_Epic_C_Tables'
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'cricketsocial'
AND TABLE_NAME IN (
  'Boards', 'Rosters', 'RosterMembers', 'BoardFans', 'BoardDirectors',
  'BoardSponsors', 'BoardInfos', 'BoardEvents', 'BoardFeeds', 'BoardFeedComments',
  'BoardFollowings', 'BoardInvitations', 'BoardRoles', 'BoardPermissions',
  'BoardRolePermissions', 'BoardRoleAssignments'
);

-- Show detailed table information
SELECT 
  TABLE_NAME as 'Table',
  TABLE_ROWS as 'Rows',
  ROUND(((data_length + index_length) / 1024), 2) as 'Size(KB)',
  ENGINE,
  TABLE_COLLATION as 'Collation'
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'cricketsocial'
AND TABLE_NAME IN (
  'Boards', 'Rosters', 'RosterMembers', 'BoardFans', 'BoardDirectors',
  'BoardSponsors', 'BoardInfos', 'BoardEvents', 'BoardFeeds', 'BoardFeedComments',
  'BoardFollowings', 'BoardInvitations', 'BoardRoles', 'BoardPermissions',
  'BoardRolePermissions', 'BoardRoleAssignments'
)
ORDER BY TABLE_NAME;

-- View Boards table structure
DESCRIBE Boards;

-- View Rosters table structure
DESCRIBE Rosters;

-- View RosterMembers table structure
DESCRIBE RosterMembers;

-- Check all foreign key constraints
SELECT 
  CONSTRAINT_NAME as 'FK',
  TABLE_NAME as 'From_Table',
  COLUMN_NAME as 'From_Column',
  REFERENCED_TABLE_NAME as 'To_Table',
  REFERENCED_COLUMN_NAME as 'To_Column'
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'cricketsocial'
AND REFERENCED_TABLE_NAME IS NOT NULL
ORDER BY TABLE_NAME;

═══════════════════════════════════════════════════════════════════════════════
SECTION 2: INSERT QUERIES (CREATE TEST DATA)
═══════════════════════════════════════════════════════════════════════════════

-- NOTE: Replace <UserId> with actual user ID from AspNetUsers table
-- Get User IDs: SELECT Id FROM AspNetUsers LIMIT 5;

-- INSERT 1: Create a Board
INSERT INTO Boards (Id, Name, BoardType, Description, OwnerId, IsActive, CreatedAt)
VALUES (UUID(), 'Mumbai Cricket League', 'League', 'Professional cricket league', '<UserId>', 1, NOW());

-- Get the Board ID for next queries
SELECT Id FROM Boards WHERE Name = 'Mumbai Cricket League' LIMIT 1;

-- INSERT 2: Create a Roster (Team)
INSERT INTO Rosters (Id, Name, BoardId, IsActive, CreatedAt)
VALUES (UUID(), 'Mumbai Indians', '<BoardId>', 1, NOW());

-- Get Roster ID
SELECT Id FROM Rosters WHERE Name = 'Mumbai Indians' LIMIT 1;

-- INSERT 3: Add a Player to Roster
INSERT INTO RosterMembers (Id, RosterId, UserId, Role, Status, JoinedAt)
VALUES (UUID(), '<RosterId>', '<UserId>', 'Batsman', 'Active', NOW());

-- INSERT 4: Add Board Fan
INSERT INTO BoardFans (Id, BoardId, UserId, FollowedAt)
VALUES (UUID(), '<BoardId>', '<UserId>', NOW());

-- INSERT 5: Create Board Feed Post
INSERT INTO BoardFeeds (Id, BoardId, UserId, Content, FeedType, IsPublished, CreatedAt)
VALUES (UUID(), '<BoardId>', '<UserId>', 'Team won the match!', 'News', 1, NOW());

-- INSERT 6: Add Comment to Feed
-- First get BoardFeedId: SELECT Id FROM BoardFeeds LIMIT 1;
INSERT INTO BoardFeedComments (Id, BoardFeedId, UserId, CommentText, CreatedAt)
VALUES (UUID(), '<BoardFeedId>', '<UserId>', 'Great performance!', NOW());

-- INSERT 7: Create Board Event
INSERT INTO BoardEvents (Id, BoardId, EventName, EventType, StartDateTime, Venue, Status, CreatedAt)
VALUES (UUID(), '<BoardId>', 'League Final', 'Match', '2026-03-15 14:00:00', 'Wankhede Stadium', 'Scheduled', NOW());

-- INSERT 8: Create Board Role
INSERT INTO BoardRoles (Id, BoardId, RoleName, Description, Level, CreatedAt)
VALUES (UUID(), '<BoardId>', 'Captain', 'Team captain with management powers', 10, NOW());

-- INSERT 9: Assign Role to User
-- First get BoardRoleId: SELECT Id FROM BoardRoles WHERE RoleName='Captain' LIMIT 1;
INSERT INTO BoardRoleAssignments (Id, BoardId, UserId, BoardRoleId, AssignedAt)
VALUES (UUID(), '<BoardId>', '<UserId>', '<BoardRoleId>', NOW());

-- INSERT 10: Create Board Permission
INSERT INTO BoardPermissions (Id, PermissionName, Description, PermissionCategory, CreatedAt)
VALUES (UUID(), 'CreateMatch', 'Permission to create match', 'Board', NOW());

-- INSERT 11: Assign Permission to Role
-- First get PermissionId: SELECT Id FROM BoardPermissions WHERE PermissionName='CreateMatch' LIMIT 1;
INSERT INTO BoardRolePermissions (Id, BoardRoleId, PermissionId, CreatedAt)
VALUES (UUID(), '<BoardRoleId>', '<PermissionId>', NOW());

-- INSERT 12: Add Board Director
INSERT INTO BoardDirectors (Id, BoardId, UserId, AppointedAt)
VALUES (UUID(), '<BoardId>', '<UserId>', NOW());

-- INSERT 13: Add Board Sponsor
INSERT INTO BoardSponsors (Id, BoardId, SponsorName, SponsorLevel, ContactInfo, Website, CreatedAt)
VALUES (UUID(), '<BoardId>', 'Tech Sponsor Inc', 'Gold', 'sponsor@techcorp.com', 'www.techcorp.com', NOW());

-- INSERT 14: Create Board Info (Profile)
INSERT INTO BoardInfos (Id, BoardId, Biography, EstablishedYear, TotalMembers, TotalMatches, WinsCount)
VALUES (UUID(), '<BoardId>', 'Leading cricket league in India', 2010, 150, 500, 250);

-- INSERT 15: Add Board Following (Subscribe)
INSERT INTO BoardFollowings (Id, BoardId, UserId, NotificationsEnabled, FollowedAt)
VALUES (UUID(), '<BoardId>', '<UserId>', 1, NOW());

-- INSERT 16: Send Board Invitation
INSERT INTO BoardInvitations (Id, BoardId, InvitedUserId, InvitedByUserId, Message, Status, CreatedAt)
VALUES (UUID(), '<BoardId>', '<InvitedUserId>', '<SenderUserId>', 'Join our cricket league!', 'Pending', NOW());

═══════════════════════════════════════════════════════════════════════════════
SECTION 3: SELECT QUERIES (READ DATA)
═══════════════════════════════════════════════════════════════════════════════

-- Get all boards
SELECT Id, Name, BoardType, OwnerId, IsActive, CreatedAt FROM Boards;

-- Get boards by type
SELECT * FROM Boards WHERE BoardType = 'League';

-- Get all rosters in a board
SELECT r.* FROM Rosters r 
WHERE r.BoardId = '<BoardId>'
ORDER BY r.CreatedAt DESC;

-- Get all players in a roster
SELECT 
  rm.Id, rm.UserId, rm.Role, rm.Status, rm.JoinedAt,
  u.Email, u.FirstName, u.LastName
FROM RosterMembers rm
JOIN AspNetUsers u ON rm.UserId = u.Id
WHERE rm.RosterId = '<RosterId>';

-- Get board followers/fans count
SELECT COUNT(*) as 'TotalFans' FROM BoardFans WHERE BoardId = '<BoardId>';

-- Get board feed posts with comments count
SELECT 
  bf.Id, bf.Title, bf.Content, bf.FeedType, bf.Likes, bf.CreatedAt,
  (SELECT COUNT(*) FROM BoardFeedComments WHERE BoardFeedId = bf.Id) as CommentCount
FROM BoardFeeds bf
WHERE bf.BoardId = '<BoardId>'
ORDER BY bf.CreatedAt DESC;

-- Get specific feed with all comments
SELECT 
  bf.Title, bf.Content, bf.CreatedAt,
  bfc.CommentText, bfc.Likes, bfc.CreatedAt as CommentDate,
  u.Email, u.FirstName
FROM BoardFeeds bf
LEFT JOIN BoardFeedComments bfc ON bf.Id = bfc.BoardFeedId
LEFT JOIN AspNetUsers u ON bfc.UserId = u.Id
WHERE bf.Id = '<BoardFeedId>'
ORDER BY bfc.CreatedAt DESC;

-- Get upcoming board events
SELECT 
  Id, EventName, EventType, StartDateTime, 
  EndDateTime, Venue, Status
FROM BoardEvents
WHERE BoardId = '<BoardId>' AND StartDateTime > NOW()
ORDER BY StartDateTime ASC;

-- Get all board roles and their permissions
SELECT 
  br.RoleName, bp.PermissionName,
  br.Description
FROM BoardRoles br
LEFT JOIN BoardRolePermissions brp ON br.Id = brp.BoardRoleId
LEFT JOIN BoardPermissions bp ON brp.PermissionId = bp.Id
WHERE br.BoardId = '<BoardId>';

-- Get users with specific role in board
SELECT 
  u.Id, u.Email, u.FirstName, u.LastName,
  br.RoleName, bra.AssignedAt
FROM BoardRoleAssignments bra
JOIN AspNetUsers u ON bra.UserId = u.Id
JOIN BoardRoles br ON bra.BoardRoleId = br.Id
WHERE bra.BoardId = '<BoardId>'
ORDER BY br.Level DESC;

-- Get board directors
SELECT 
  u.Email, u.FirstName, u.LastName, bd.AppointedAt
FROM BoardDirectors bd
JOIN AspNetUsers u ON bd.UserId = u.Id
WHERE bd.BoardId = '<BoardId>';

-- Get board sponsors
SELECT 
  SponsorName, SponsorLevel, ContactInfo, Website, StartDate, EndDate
FROM BoardSponsors
WHERE BoardId = '<BoardId>'
ORDER BY SponsorLevel DESC;

-- Get board profile info
SELECT 
  Biography, EstablishedYear, TotalMembers, TotalMatches, WinsCount, LossesCount, Achievements
FROM BoardInfos
WHERE BoardId = '<BoardId>';

-- Get pending board invitations
SELECT 
  i.Message, i.CreatedAt, i.ExpiresAt,
  u.Email as InvitedUser, s.Email as InvitedBy
FROM BoardInvitations i
JOIN AspNetUsers u ON i.InvitedUserId = u.Id
JOIN AspNetUsers s ON i.InvitedByUserId = s.Id
WHERE i.BoardId = '<BoardId>' AND i.Status = 'Pending';

═══════════════════════════════════════════════════════════════════════════════
SECTION 4: UPDATE QUERIES (MODIFY DATA)
═══════════════════════════════════════════════════════════════════════════════

-- Update board information
UPDATE Boards SET 
  Name = 'New Board Name',
  Description = 'Updated description',
  City = 'Mumbai',
  State = 'Maharashtra',
  Country = 'India'
WHERE Id = '<BoardId>';

-- Archive a board
UPDATE Boards SET IsActive = 0 WHERE Id = '<BoardId>';

-- Update roster member status
UPDATE RosterMembers SET 
  Status = 'Inactive'
WHERE RosterId = '<RosterId>' AND UserId = '<UserId>';

-- Update board event status
UPDATE BoardEvents SET 
  Status = 'Completed'
WHERE Id = '<EventId>';

-- Like a feed post
UPDATE BoardFeeds SET Likes = Likes + 1 WHERE Id = '<BoardFeedId>';

-- Like a comment
UPDATE BoardFeedComments SET Likes = Likes + 1 WHERE Id = '<CommentId>';

-- Accept board invitation
UPDATE BoardInvitations SET 
  Status = 'Accepted',
  RespondedAt = NOW()
WHERE Id = '<InvitationId>';

-- Enable/disable notifications for board following
UPDATE BoardFollowings SET 
  NotificationsEnabled = 1
WHERE BoardId = '<BoardId>' AND UserId = '<UserId>';

═══════════════════════════════════════════════════════════════════════════════
SECTION 5: DELETE QUERIES (REMOVE DATA)
═══════════════════════════════════════════════════════════════════════════════

-- Delete a board (CASCADE deletes all related tables)
DELETE FROM Boards WHERE Id = '<BoardId>';

-- Remove a player from roster
DELETE FROM RosterMembers WHERE Id = '<RosterMemberId>';

-- Remove board fan
DELETE FROM BoardFans WHERE Id = '<BoardFanId>';

-- Delete a feed post (CASCADE deletes comments)
DELETE FROM BoardFeeds WHERE Id = '<BoardFeedId>';

-- Delete an event
DELETE FROM BoardEvents WHERE Id = '<EventId>';

-- Remove director role
DELETE FROM BoardDirectors WHERE Id = '<BoardDirectorId>';

-- Decline/delete invitation
DELETE FROM BoardInvitations WHERE Id = '<InvitationId>';

-- Unfollow board
DELETE FROM BoardFollowings WHERE Id = '<BoardFollowingId>';

-- Remove role assignment
DELETE FROM BoardRoleAssignments WHERE Id = '<RoleAssignmentId>';

═══════════════════════════════════════════════════════════════════════════════
SECTION 6: COMPLEX QUERIES (JOIN & ANALYTICS)
═══════════════════════════════════════════════════════════════════════════════

-- Get board with all member count
SELECT 
  b.Id, b.Name, b.BoardType,
  (SELECT COUNT(*) FROM Rosters WHERE BoardId = b.Id) as TotalRosters,
  (SELECT COUNT(*) FROM RosterMembers 
   WHERE RosterId IN (SELECT Id FROM Rosters WHERE BoardId = b.Id)) as TotalPlayers,
  (SELECT COUNT(*) FROM BoardFans WHERE BoardId = b.Id) as TotalFans,
  (SELECT COUNT(*) FROM BoardFeeds WHERE BoardId = b.Id) as TotalPosts,
  b.CreatedAt
FROM Boards b;

-- Get most active boards (by feed posts)
SELECT 
  b.Id, b.Name,
  COUNT(bf.Id) as PostCount,
  COUNT(DISTINCT bf.UserId) as ActiveUsers
FROM Boards b
LEFT JOIN BoardFeeds bf ON b.Id = bf.BoardId
GROUP BY b.Id
ORDER BY PostCount DESC
LIMIT 10;

-- Get teams with most players
SELECT 
  b.Name as BoardName,
  r.Name as RosterName,
  COUNT(rm.Id) as PlayerCount
FROM Rosters r
JOIN Boards b ON r.BoardId = b.Id
LEFT JOIN RosterMembers rm ON r.Id = rm.RosterId
GROUP BY r.Id
ORDER BY PlayerCount DESC;

-- Get user activity (boards, rosters, posts)
SELECT 
  u.Email, u.FirstName,
  COUNT(DISTINCT b.Id) as BoardsOwned,
  COUNT(DISTINCT r.Id) as RostersJoined,
  COUNT(DISTINCT bf.Id) as PostsMade
FROM AspNetUsers u
LEFT JOIN Boards b ON u.Id = b.OwnerId
LEFT JOIN RosterMembers rm ON u.Id = rm.UserId
LEFT JOIN Rosters r ON rm.RosterId = r.Id
LEFT JOIN BoardFeeds bf ON u.Id = bf.UserId
WHERE u.Email = '<user@example.com>'
GROUP BY u.Id;

-- Get permission matrix for roles
SELECT 
  br.RoleName,
  GROUP_CONCAT(DISTINCT bp.PermissionName SEPARATOR ', ') as Permissions
FROM BoardRoles br
LEFT JOIN BoardRolePermissions brp ON br.Id = brp.BoardRoleId
LEFT JOIN BoardPermissions bp ON brp.PermissionId = bp.Id
GROUP BY br.Id;

═══════════════════════════════════════════════════════════════════════════════
SECTION 7: TABLE RELATIONSHIP QUERIES
═══════════════════════════════════════════════════════════════════════════════

-- View Boards → Rosters relationship
SELECT 
  b.Name as Board,
  r.Name as Roster,
  COUNT(rm.Id) as MemberCount
FROM Boards b
JOIN Rosters r ON b.Id = r.BoardId
LEFT JOIN RosterMembers rm ON r.Id = rm.RosterId
GROUP BY r.Id;

-- View full hierarchy (Board → Roster → Players)
SELECT 
  b.Name as Board,
  r.Name as Roster,
  u.Email as Player,
  rm.Role,
  rm.Status
FROM Boards b
JOIN Rosters r ON b.Id = r.BoardId
JOIN RosterMembers rm ON r.Id = rm.RosterId
JOIN AspNetUsers u ON rm.UserId = u.Id
ORDER BY b.Name, r.Name, u.Email;

-- View all user permissions in a board
SELECT 
  u.Email,
  br.RoleName,
  GROUP_CONCAT(DISTINCT bp.PermissionName SEPARATOR ', ') as UserPermissions
FROM BoardRoleAssignments bra
JOIN AspNetUsers u ON bra.UserId = u.Id
JOIN BoardRoles br ON bra.BoardRoleId = br.Id
LEFT JOIN BoardRolePermissions brp ON br.Id = brp.BoardRoleId
LEFT JOIN BoardPermissions bp ON brp.PermissionId = bp.Id
WHERE bra.BoardId = '<BoardId>'
GROUP BY u.Id;

═══════════════════════════════════════════════════════════════════════════════
SECTION 8: QUICK STATS QUERIES
═══════════════════════════════════════════════════════════════════════════════

-- Database size statistics
SELECT 
  'Total Tables' as Metric,
  COUNT(*) as Value
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'cricketsocial';

-- Data volume per table
SELECT 
  TABLE_NAME as Table,
  TABLE_ROWS as Rows,
  ROUND((data_length + index_length) / 1024 / 1024, 2) as SizeMB
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'cricketsocial'
ORDER BY (data_length + index_length) DESC;

-- Latest activities
SELECT 'Latest Boards' as Activity, MAX(CreatedAt) as Date FROM Boards
UNION ALL
SELECT 'Latest Rosters', MAX(CreatedAt) FROM Rosters
UNION ALL
SELECT 'Latest Posts', MAX(CreatedAt) FROM BoardFeeds
UNION ALL
SELECT 'Latest Events', MAX(StartDateTime) FROM BoardEvents;

═══════════════════════════════════════════════════════════════════════════════
NOTES
═══════════════════════════════════════════════════════════════════════════════

• All tables use GUID (UUID) for IDs
• All timestamps use datetime(6) for microsecond precision
• Foreign keys use CASCADE DELETE for referential integrity
• Unique constraints prevent duplicate entries (user can't join same roster twice)
• All queries use collation: UTF8MB4_0900_AI_CI
• Chart supports emoji in text fields

═══════════════════════════════════════════════════════════════════════════════
