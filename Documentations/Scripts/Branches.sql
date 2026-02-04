/*
 Navicat Premium Dump SQL

 Source Server         : LocalDB
 Source Server Type    : SQL Server
 Source Server Version : 12006024 (12.00.6024)
 Source Host           : .:1433
 Source Catalog        : RevPayClientDB
 Source Schema         : dbo

 Target Server Type    : SQL Server
 Target Server Version : 12006024 (12.00.6024)
 File Encoding         : 65001

 Date: 19/05/2025 05:37:56
*/


-- ----------------------------
-- Table structure for Branches
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Branches]') AND type IN ('U'))
	DROP TABLE [dbo].[Branches]
GO

CREATE TABLE [dbo].[Branches] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [BranchCode] nvarchar(25) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [BranchName] nvarchar(2050) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [BranchAddress] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RowVersion] timestamp  NOT NULL
)
GO

ALTER TABLE [dbo].[Branches] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for Branches
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Branches]', RESEED, 2)
GO

