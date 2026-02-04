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

 Date: 19/05/2025 05:32:05
*/


-- ----------------------------
-- Table structure for Agencies
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Agencies]') AND type IN ('U'))
	DROP TABLE [dbo].[Agencies]
GO

CREATE TABLE [dbo].[Agencies] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [AgencyOrcFullName] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AgencyRef] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [FullName] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [HeadRef] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [OrcAgency] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Status] int  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Agencies] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for Agencies
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Agencies]', RESEED, 1020)
GO

