-- ═══════════════════════════════════════════════════════════════════════════════
-- EPIC C: VERIFICATION & VALIDATION QUERIES
-- ═══════════════════════════════════════════════════════════════════════════════
--
-- Purpose: Verify all 16 Epic C tables were created correctly
-- Run this script AFTER running: EPIC-C-CREATE-ALL-TABLES.sql
-- Status: Safe - Read-only analysis queries only
--
-- ═══════════════════════════════════════════════════════════════════════════════

USE cricketsocial;

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 1: List all Epic C tables with row counts and sizes
-- ═══════════════════════════════════════════════════════════════════════════════

SELECT 
  ROW_NUMBER() OVER (ORDER BY TABLE_NAME) as 'No',
  TABLE_NAME as 'Table Name',
  TABLE_ROWS as 'Row Count',
  ROUND(((data_length + index_length) / 1024), 2) as 'Size (KB)',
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

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 2: Summary - Count Epic C tables
-- ═══════════════════════════════════════════════════════════════════════════════

SELECT 
  COUNT(*) as 'Total_Epic_C_Tables_Found'
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'cricketsocial'
AND TABLE_NAME IN (
  'Boards', 'Rosters', 'RosterMembers', 'BoardFans', 'BoardDirectors',
  'BoardSponsors', 'BoardInfos', 'BoardEvents', 'BoardFeeds', 'BoardFeedComments',
  'BoardFollowings', 'BoardInvitations', 'BoardRoles', 'BoardPermissions',
  'BoardRolePermissions', 'BoardRoleAssignments'
);

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 3: Verify Boards table structure
-- ═══════════════════════════════════════════════════════════════════════════════

SHOW CREATE TABLE Boards\G

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 4: Verify Rosters table structure
-- ═══════════════════════════════════════════════════════════════════════════════

SHOW CREATE TABLE Rosters\G

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 5: List all foreign key constraints for Epic C tables
-- ═══════════════════════════════════════════════════════════════════════════════

SELECT 
  CONSTRAINT_NAME as 'FK_Name',
  TABLE_NAME as 'From_Table',
  COLUMN_NAME as 'From_Column',
  REFERENCED_TABLE_NAME as 'To_Table',
  REFERENCED_COLUMN_NAME as 'To_Column'
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'cricketsocial'
AND REFERENCED_TABLE_NAME IS NOT NULL
AND TABLE_NAME IN (
  'Boards', 'Rosters', 'RosterMembers', 'BoardFans', 'BoardDirectors',
  'BoardSponsors', 'BoardInfos', 'BoardEvents', 'BoardFeeds', 'BoardFeedComments',
  'BoardFollowings', 'BoardInvitations', 'BoardRoles', 'BoardPermissions',
  'BoardRolePermissions', 'BoardRoleAssignments'
)
ORDER BY TABLE_NAME, CONSTRAINT_NAME;

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 6: Verify collation consistency
-- ═══════════════════════════════════════════════════════════════════════════════

SELECT 
  TABLE_NAME as 'Table_Name',
  TABLE_COLLATION as 'Collation',
  CASE 
    WHEN TABLE_COLLATION = 'utf8mb4_0900_ai_ci' THEN 'OK'
    ELSE 'MISMATCH'
  END as 'Status'
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'cricketsocial'
AND TABLE_NAME IN (
  'Boards', 'Rosters', 'RosterMembers', 'BoardFans', 'BoardDirectors',
  'BoardSponsors', 'BoardInfos', 'BoardEvents', 'BoardFeeds', 'BoardFeedComments',
  'BoardFollowings', 'BoardInvitations', 'BoardRoles', 'BoardPermissions',
  'BoardRolePermissions', 'BoardRoleAssignments'
)
ORDER BY TABLE_NAME;

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 7: Show all columns for Boards table
-- ═══════════════════════════════════════════════════════════════════════════════

SELECT 
  ORDINAL_POSITION as 'Pos',
  COLUMN_NAME as 'Column',
  COLUMN_TYPE as 'Type',
  IS_NULLABLE as 'Nullable',
  COLUMN_KEY as 'Key',
  COLUMN_DEFAULT as 'Default',
  COLUMN_COMMENT as 'Comment'
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'cricketsocial' AND TABLE_NAME = 'Boards'
ORDER BY ORDINAL_POSITION;

-- ═══════════════════════════════════════════════════════════════════════════════
-- QUERY 8: Total database statistics
-- ═══════════════════════════════════════════════════════════════════════════════

SELECT 
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='cricketsocial') as 'Total_Tables_In_DB',
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES 
   WHERE TABLE_SCHEMA='cricketsocial' 
   AND TABLE_NAME IN ('Boards', 'Rosters', 'RosterMembers', 'BoardFans', 'BoardDirectors',
                      'BoardSponsors', 'BoardInfos', 'BoardEvents', 'BoardFeeds', 'BoardFeedComments',
                      'BoardFollowings', 'BoardInvitations', 'BoardRoles', 'BoardPermissions',
                      'BoardRolePermissions', 'BoardRoleAssignments')) as 'Epic_C_Tables_Created',
  16 as 'Epic_C_Tables_Expected',
  ROUND(SUM(data_length + index_length) / 1024 / 1024, 2) as 'Total_Size_MB'
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'cricketsocial';

-- ═══════════════════════════════════════════════════════════════════════════════
-- COMPLETION CHECK
-- ═══════════════════════════════════════════════════════════════════════════════
-- If all queries above return data correctly:
-- ✓ All 16 Epic C tables exist
-- ✓ Foreign keys are properly configured
-- ✓ Collation is consistent (UTF8MB4_0900_AI_CI)
-- ✓ Database is ready for data insertion
-- ✓ API can be started to test CRUD operations
-- ═══════════════════════════════════════════════════════════════════════════════
