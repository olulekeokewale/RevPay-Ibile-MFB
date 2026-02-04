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

 Date: 20/01/2025 03:11:43
*/


-- ----------------------------
-- Table structure for Receipts
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Receipts]') AND type IN ('U'))
	DROP TABLE [dbo].[Receipts]
GO

CREATE TABLE [dbo].[Receipts] (
  [Id] bigint  IDENTITY(1,1) NOT NULL,
  [TransactionId] bigint  NOT NULL,
  [PayerID] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [BillReferenceNo] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [TransID] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [TransCode] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [ReceiptNumber] nvarchar(max) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [CreatedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [LastModifiedBy] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Created] datetime2(7)  NULL,
  [Updated] datetime2(7)  NULL,
  [RowVersion] timestamp  NULL
)
GO

ALTER TABLE [dbo].[Receipts] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Auto increment value for Receipts
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Receipts]', RESEED, 2)
GO

