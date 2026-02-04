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

 Date: 19/05/2025 05:34:08
*/


-- ----------------------------
-- Table structure for BillTypes
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[BillTypes]') AND type IN ('U'))
	DROP TABLE [dbo].[BillTypes]
GO

CREATE TABLE [dbo].[BillTypes] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [Type] nvarchar(1500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[BillTypes] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for BillTypes
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[BillTypes]', RESEED, 5)
GO

