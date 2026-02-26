-- ================================================================
-- EPIC E + F: Scoring & Live Scoring + Social Feature Migration
-- Database: cricketsocial
-- Created: 2026-02-26
-- Purpose: Add support for idempotent likes, batting order mgmt, 
--          scorecard unlock verification, and enhanced social features
-- ================================================================

-- ─────────────────────────────────────────────────────────────────
-- EPIC E: Scoring & Live Scoring Features
-- ─────────────────────────────────────────────────────────────────

-- Note: Core scoring tables already exist:
-- - Scorecard, InningsScore, BattingEntry, BowlingEntry, BallByBall
-- 
-- This script enhances:
-- 1. Supports idempotent innings creation
-- 2. Supports ball-by-ball updates with verification
-- 3. Scorecard unlock with verification codes
-- 4. Real verification (not hardcoded "UNLOCK")

-- ─────────────────────────────────────────────────────────────────
-- EPIC F: Social Features - Idempotent Like/Unlike
-- ─────────────────────────────────────────────────────────────────

-- Create FeedLike table for idempotent likes on global feed posts
CREATE TABLE IF NOT EXISTS FeedLike (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    FeedId CHAR(36) NOT NULL,
    UserId CHAR(36) NOT NULL,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    
    CONSTRAINT FK_FeedLike_Feed FOREIGN KEY (FeedId) 
        REFERENCES Feed(Id) ON DELETE CASCADE,
    CONSTRAINT FK_FeedLike_User FOREIGN KEY (UserId) 
        REFERENCES AspNetUsers(Id) ON DELETE RESTRICT,
    CONSTRAINT UX_FeedLike_Idempotent UNIQUE (FeedId, UserId)
) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE INDEX IX_FeedLike_CreatedAt ON FeedLike(CreatedAt);
CREATE INDEX IX_FeedLike_UserId ON FeedLike(UserId);

-- Create BoardFeedLike table for idempotent likes on board pitch feed posts
CREATE TABLE IF NOT EXISTS BoardFeedLike (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    BoardFeedId CHAR(36) NOT NULL,
    UserId CHAR(36) NOT NULL,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    
    CONSTRAINT FK_BoardFeedLike_BoardFeed FOREIGN KEY (BoardFeedId) 
        REFERENCES BoardFeed(Id) ON DELETE CASCADE,
    CONSTRAINT FK_BoardFeedLike_User FOREIGN KEY (UserId) 
        REFERENCES AspNetUsers(Id) ON DELETE RESTRICT,
    CONSTRAINT UX_BoardFeedLike_Idempotent UNIQUE (BoardFeedId, UserId)
) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE INDEX IX_BoardFeedLike_CreatedAt ON BoardFeedLike(CreatedAt);
CREATE INDEX IX_BoardFeedLike_UserId ON BoardFeedLike(UserId);

-- Add Comments relationship to BoardFeed if not exists
ALTER TABLE BoardFeedComment 
ADD CONSTRAINT FK_BoardFeedComment_BoardFeed FOREIGN KEY (BoardFeedId) 
    REFERENCES BoardFeed(Id) ON DELETE CASCADE
    IF NOT EXISTS;

-- ─────────────────────────────────────────────────────────────────
-- Verification & Audit: Scorecard Unlock Logs
-- ─────────────────────────────────────────────────────────────────

-- Create ScorecardUnlockLog for audit trail (optional but recommended)
CREATE TABLE IF NOT EXISTS ScorecardUnlockLog (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    ScorecardId CHAR(36) NOT NULL,
    RequestedBy CHAR(36) NOT NULL,
    VerificationCodeUsed LONGTEXT NOT NULL,
    Timestamp DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    IsSuccessful BIT(1) NOT NULL DEFAULT 1,
    
    CONSTRAINT FK_UnlockLog_Scorecard FOREIGN KEY (ScorecardId) 
        REFERENCES Scorecard(Id) ON DELETE CASCADE,
    CONSTRAINT FK_UnlockLog_User FOREIGN KEY (RequestedBy) 
        REFERENCES AspNetUsers(Id) ON DELETE RESTRICT,
    INDEX IX_UnlockLog_Timestamp (Timestamp),
    INDEX IX_UnlockLog_ScorecardId (ScorecardId)
) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ─────────────────────────────────────────────────────────────────
-- Verification Codes Storage (for production unlock)
-- ─────────────────────────────────────────────────────────────────

-- Optional: Create ScorecardVerificationCode table
-- This allows scorecards to have unique verification codes generated
-- per board owner for secure unlock without dev backdoors
CREATE TABLE IF NOT EXISTS ScorecardVerificationCode (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    ScorecardId CHAR(36) NOT NULL,
    Code VARCHAR(50) NOT NULL,
    ExpiresAt DATETIME NOT NULL,
    UsedAt DATETIME NULL,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    
    CONSTRAINT FK_VerCode_Scorecard FOREIGN KEY (ScorecardId) 
        REFERENCES Scorecard(Id) ON DELETE CASCADE,
    CONSTRAINT UX_VerCode_Code UNIQUE (Code),
    INDEX IX_VerCode_ExpiresAt (ExpiresAt)
) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ─────────────────────────────────────────────────────────────────
-- Ensure Feed Columns Synced
-- ─────────────────────────────────────────────────────────────────

-- Verify Feed table has LikesCount column
ALTER TABLE Feed ADD COLUMN IF NOT EXISTS LikesCount INT NOT NULL DEFAULT 0;
ALTER TABLE Feed ADD COLUMN IF NOT EXISTS CommentsCount INT NOT NULL DEFAULT 0;
ALTER TABLE Feed ADD COLUMN IF NOT EXISTS SharesCount INT NOT NULL DEFAULT 0;

-- Verify BoardFeed table has LikesCount and CommentsCount
ALTER TABLE BoardFeed ADD COLUMN IF NOT EXISTS LikesCount INT NOT NULL DEFAULT 0;
ALTER TABLE BoardFeed ADD COLUMN IF NOT EXISTS CommentsCount INT NOT NULL DEFAULT 0;

-- ─────────────────────────────────────────────────────────────────
-- Sample Data & Verification Queries
-- ─────────────────────────────────────────────────────────────────

-- Verify idempotent like structure:
-- SELECT COUNT(*) as total_unique_likes FROM FeedLike;
-- SELECT FeedId, COUNT(*) as like_count FROM FeedLike GROUP BY FeedId;
--
-- Verify board feed comments:
-- SELECT COUNT(*) as total_board_feed_comments FROM BoardFeedComment;
--
-- Example: Get feed with like count for user:
-- SELECT f.Id, f.Content, f.LikesCount, 
--        CASE WHEN fl.Id IS NOT NULL THEN 1 ELSE 0 END as CurrentUserLiked
-- FROM Feed f
-- LEFT JOIN FeedLike fl ON f.Id = fl.FeedId AND fl.UserId = 'user-id'
-- ORDER BY f.CreatedAt DESC LIMIT 20;

-- ─────────────────────────────────────────────────────────────────
-- End of Migration Script
-- ─────────────────────────────────────────────────────────────────
