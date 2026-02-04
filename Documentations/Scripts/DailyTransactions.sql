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

 Date: 25/03/2025 14:34:00
*/


-- ----------------------------
-- Table structure for DailyTransactions
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[DailyTransactions]') AND type IN ('U'))
	DROP TABLE [dbo].[DailyTransactions]
GO

CREATE TABLE [dbo].[DailyTransactions] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [BillId] bigint  NOT NULL,
  [BranchCode] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [TransactionToken] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [PayerID] nvarchar(25) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [RetrievalReferenceNo] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [BillType] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CurrencyCode] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [BillReferenceNo] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Amount] decimal(18,2)  NULL,
  [Narration] nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [BankNote] nvarchar(2500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [IsAuthorized] bit  NULL,
  [PaymentPushed] bit  NULL,
  [TransactionStatus] nvarchar(25) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [DateSuccessful] datetime2(7)  NULL,
  [DateAuthorized] datetime2(7)  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AuthorizedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NOT NULL
)
GO

ALTER TABLE [dbo].[DailyTransactions] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for DailyTransactions
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[DailyTransactions]', RESEED, 30056)
GO

