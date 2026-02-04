/*
 Navicat Premium Dump SQL

 Source Server         : Local
 Source Server Type    : SQL Server
 Source Server Version : 12006024 (12.00.6024)
 Source Host           : .:1433
 Source Catalog        : RevPayClientDb
 Source Schema         : dbo

 Target Server Type    : SQL Server
 Target Server Version : 12006024 (12.00.6024)
 File Encoding         : 65001

 Date: 24/02/2025 17:00:32
*/


-- ----------------------------
-- Table structure for Sweeps
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Sweeps]') AND type IN ('U'))
	DROP TABLE [dbo].[Sweeps]
GO

CREATE TABLE [dbo].[Sweeps] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [SweepDate] date  NOT NULL,
  [SweepType] int  NULL,
  [SourceAccount] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [DestinationAccount] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AccountClosingBalance] decimal(18,2)  NULL,
  [DebitRRN] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [DebitReferenceNo] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [DebitNarration] nvarchar(2500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [DebitStatus] int  NULL,
  [CreditRRN] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreditBillReferenceNo] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreditNarration] nvarchar(2500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreditStatus] int  NULL,
  [DestinationBank] nvarchar(2500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [TellerID] nvarchar(10) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Status] int  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Sweeps] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for Sweeps
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Sweeps]', RESEED, 1)
GO

