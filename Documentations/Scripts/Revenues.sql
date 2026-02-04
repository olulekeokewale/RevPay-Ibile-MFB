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

 Date: 19/05/2025 05:40:27
*/


-- ----------------------------
-- Table structure for Revenues
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Revenues]') AND type IN ('U'))
	DROP TABLE [dbo].[Revenues]
GO

CREATE TABLE [dbo].[Revenues] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [AgencyHead] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RevCode] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RevName] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [OrcRev] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AgencyOrcRevName] nvarchar(4000) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Revenues] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for Revenues
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Revenues]', RESEED, 39410)
GO

