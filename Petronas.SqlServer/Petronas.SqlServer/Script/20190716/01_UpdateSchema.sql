/*
Run this script on:

        ..UAUC_Prod_20190716    -  This database will be modified

to synchronize it with:

        10.14.74.181.HSSE_UAUC_Prod_20190704

You are recommended to back up your database before running this script

Script created by SQL Compare version 13.3.5.6244 from Red Gate Software Ltd at 7/16/2019 2:19:29 AM

*/
SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL Serializable
GO
BEGIN TRANSACTION
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Altering [dbo].[MDChecklist]'
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
ALTER TABLE [dbo].[MDChecklist] ADD
[ColorCode] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Altering [dbo].[MDEnterprise]'
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
ALTER TABLE [dbo].[MDEnterprise] ADD
[ColorCode] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Altering [dbo].[UAUCReport]'
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
ALTER TABLE [dbo].[UAUCReport] ADD
[BuId] [uniqueidentifier] NULL
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_BuId] on [dbo].[UAUCReport]'
GO
CREATE NONCLUSTERED INDEX [IX_BuId] ON [dbo].[UAUCReport] ([BuId])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_MDEnterpriseId] on [dbo].[UAUCReport]'
GO
CREATE NONCLUSTERED INDEX [IX_MDEnterpriseId] ON [dbo].[UAUCReport] ([MDEnterpriseId])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Altering [dbo].[UserTemplateUploadHistories]'
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
ALTER TABLE [dbo].[UserTemplateUploadHistories] ADD
[Error] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [dbo].[ImportTemplateUploadHistories]'
GO
CREATE TABLE [dbo].[ImportTemplateUploadHistories]
(
[Id] [uniqueidentifier] NOT NULL,
[FileName] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[MimeType] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Content] [varbinary] (max) NOT NULL,
[Error] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Description] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Progress] [int] NOT NULL,
[Category] [int] NOT NULL,
[TotalRecords] [int] NOT NULL,
[IsActive] [bit] NOT NULL,
[IsDeleted] [bit] NOT NULL,
[InsertedById] [uniqueidentifier] NOT NULL,
[InsertedAt] [datetime] NOT NULL,
[UpdatedById] [uniqueidentifier] NOT NULL,
[UpdatedAt] [datetime] NOT NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_dbo.ImportTemplateUploadHistories] on [dbo].[ImportTemplateUploadHistories]'
GO
ALTER TABLE [dbo].[ImportTemplateUploadHistories] ADD CONSTRAINT [PK_dbo.ImportTemplateUploadHistories] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_InsertedById] on [dbo].[ImportTemplateUploadHistories]'
GO
CREATE NONCLUSTERED INDEX [IX_InsertedById] ON [dbo].[ImportTemplateUploadHistories] ([InsertedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_IsDeleted] on [dbo].[ImportTemplateUploadHistories]'
GO
CREATE NONCLUSTERED INDEX [IX_IsDeleted] ON [dbo].[ImportTemplateUploadHistories] ([IsDeleted])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_UpdatedById] on [dbo].[ImportTemplateUploadHistories]'
GO
CREATE NONCLUSTERED INDEX [IX_UpdatedById] ON [dbo].[ImportTemplateUploadHistories] ([UpdatedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [dbo].[UAUCAnalytic]'
GO
CREATE TABLE [dbo].[UAUCAnalytic]
(
[Id] [uniqueidentifier] NOT NULL,
[IllnessInjury] [bit] NULL,
[FireExplosion] [bit] NULL,
[Lopc] [bit] NULL,
[PotentialZetoId] [uniqueidentifier] NULL,
[Rid] [tinyint] NULL,
[DescTranslated] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[WordCount] [tinyint] NULL,
[ElementCount] [tinyint] NULL,
[LocationModified] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[SiteModified] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[LocLvl3] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[LocLvl4] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[OpuName] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[BussUnit] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IsDeleted] [bit] NOT NULL,
[InsertedById] [uniqueidentifier] NOT NULL,
[InsertedAt] [datetime] NOT NULL,
[UpdatedById] [uniqueidentifier] NOT NULL,
[UpdatedAt] [datetime] NOT NULL,
[PoorQuality] [bit] NULL,
[SubmittedDate] [datetime] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_dbo.UAUCAnalytic] on [dbo].[UAUCAnalytic]'
GO
ALTER TABLE [dbo].[UAUCAnalytic] ADD CONSTRAINT [PK_dbo.UAUCAnalytic] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_Id] on [dbo].[UAUCAnalytic]'
GO
CREATE NONCLUSTERED INDEX [IX_Id] ON [dbo].[UAUCAnalytic] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_InsertedById] on [dbo].[UAUCAnalytic]'
GO
CREATE NONCLUSTERED INDEX [IX_InsertedById] ON [dbo].[UAUCAnalytic] ([InsertedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_IsDeleted] on [dbo].[UAUCAnalytic]'
GO
CREATE NONCLUSTERED INDEX [IX_IsDeleted] ON [dbo].[UAUCAnalytic] ([IsDeleted])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_PotentialZetoId] on [dbo].[UAUCAnalytic]'
GO
CREATE NONCLUSTERED INDEX [IX_PotentialZetoId] ON [dbo].[UAUCAnalytic] ([PotentialZetoId])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_UpdatedById] on [dbo].[UAUCAnalytic]'
GO
CREATE NONCLUSTERED INDEX [IX_UpdatedById] ON [dbo].[UAUCAnalytic] ([UpdatedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [dbo].[UAUCAnalyticZeto]'
GO
CREATE TABLE [dbo].[UAUCAnalyticZeto]
(
[Id] [uniqueidentifier] NOT NULL,
[ZetoDescription] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IsDeleted] [bit] NOT NULL,
[InsertedById] [uniqueidentifier] NOT NULL,
[InsertedAt] [datetime] NOT NULL,
[UpdatedById] [uniqueidentifier] NOT NULL,
[UpdatedAt] [datetime] NOT NULL,
[Image] [varbinary] (max) NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_dbo.UAUCAnalyticZeto] on [dbo].[UAUCAnalyticZeto]'
GO
ALTER TABLE [dbo].[UAUCAnalyticZeto] ADD CONSTRAINT [PK_dbo.UAUCAnalyticZeto] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_InsertedById] on [dbo].[UAUCAnalyticZeto]'
GO
CREATE NONCLUSTERED INDEX [IX_InsertedById] ON [dbo].[UAUCAnalyticZeto] ([InsertedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_IsDeleted] on [dbo].[UAUCAnalyticZeto]'
GO
CREATE NONCLUSTERED INDEX [IX_IsDeleted] ON [dbo].[UAUCAnalyticZeto] ([IsDeleted])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_UpdatedById] on [dbo].[UAUCAnalyticZeto]'
GO
CREATE NONCLUSTERED INDEX [IX_UpdatedById] ON [dbo].[UAUCAnalyticZeto] ([UpdatedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [dbo].[UAUCAnalyticPreprocessing]'
GO
CREATE TABLE [dbo].[UAUCAnalyticPreprocessing]
(
[Id] [uniqueidentifier] NOT NULL,
[People] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Entity] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Issue] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[SpecLocation] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Activity] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IsDeleted] [bit] NOT NULL,
[InsertedById] [uniqueidentifier] NOT NULL,
[InsertedAt] [datetime] NOT NULL,
[UpdatedById] [uniqueidentifier] NOT NULL,
[UpdatedAt] [datetime] NOT NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_dbo.UAUCAnalyticPreprocessing] on [dbo].[UAUCAnalyticPreprocessing]'
GO
ALTER TABLE [dbo].[UAUCAnalyticPreprocessing] ADD CONSTRAINT [PK_dbo.UAUCAnalyticPreprocessing] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_Id] on [dbo].[UAUCAnalyticPreprocessing]'
GO
CREATE NONCLUSTERED INDEX [IX_Id] ON [dbo].[UAUCAnalyticPreprocessing] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_InsertedById] on [dbo].[UAUCAnalyticPreprocessing]'
GO
CREATE NONCLUSTERED INDEX [IX_InsertedById] ON [dbo].[UAUCAnalyticPreprocessing] ([InsertedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_IsDeleted] on [dbo].[UAUCAnalyticPreprocessing]'
GO
CREATE NONCLUSTERED INDEX [IX_IsDeleted] ON [dbo].[UAUCAnalyticPreprocessing] ([IsDeleted])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_UpdatedById] on [dbo].[UAUCAnalyticPreprocessing]'
GO
CREATE NONCLUSTERED INDEX [IX_UpdatedById] ON [dbo].[UAUCAnalyticPreprocessing] ([UpdatedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [dbo].[UAUCIncident]'
GO
CREATE TABLE [dbo].[UAUCIncident]
(
[Id] [uniqueidentifier] NOT NULL,
[IncidentNo] [nvarchar] (255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[IncidentTitle] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IncidentDescription] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IncidentType] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IncidentDateTime] [datetime] NULL,
[LocationName] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[OpuName] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Status] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IsDeleted] [bit] NOT NULL,
[InsertedById] [uniqueidentifier] NOT NULL,
[InsertedAt] [datetime] NOT NULL,
[UpdatedById] [uniqueidentifier] NOT NULL,
[UpdatedAt] [datetime] NOT NULL,
[OpuId] [uniqueidentifier] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_dbo.UAUCIncident] on [dbo].[UAUCIncident]'
GO
ALTER TABLE [dbo].[UAUCIncident] ADD CONSTRAINT [PK_dbo.UAUCIncident] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_InsertedById] on [dbo].[UAUCIncident]'
GO
CREATE NONCLUSTERED INDEX [IX_InsertedById] ON [dbo].[UAUCIncident] ([InsertedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_IsDeleted] on [dbo].[UAUCIncident]'
GO
CREATE NONCLUSTERED INDEX [IX_IsDeleted] ON [dbo].[UAUCIncident] ([IsDeleted])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_OpuId] on [dbo].[UAUCIncident]'
GO
CREATE NONCLUSTERED INDEX [IX_OpuId] ON [dbo].[UAUCIncident] ([OpuId])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_UpdatedById] on [dbo].[UAUCIncident]'
GO
CREATE NONCLUSTERED INDEX [IX_UpdatedById] ON [dbo].[UAUCIncident] ([UpdatedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Altering [dbo].[UAUCReportChecklist]'
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
ALTER TABLE [dbo].[UAUCReportChecklist] ADD
[ParentChecklistId] [uniqueidentifier] NULL
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_ChecklistId] on [dbo].[UAUCReportChecklist]'
GO
CREATE NONCLUSTERED INDEX [IX_ChecklistId] ON [dbo].[UAUCReportChecklist] ([ChecklistId])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_ParentChecklistId] on [dbo].[UAUCReportChecklist]'
GO
CREATE NONCLUSTERED INDEX [IX_ParentChecklistId] ON [dbo].[UAUCReportChecklist] ([ParentChecklistId])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[ImportTemplateUploadHistories]'
GO
ALTER TABLE [dbo].[ImportTemplateUploadHistories] ADD CONSTRAINT [FK_dbo.ImportTemplateUploadHistories_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCAnalyticPreprocessing]'
GO
ALTER TABLE [dbo].[UAUCAnalyticPreprocessing] ADD CONSTRAINT [FK_dbo.UAUCAnalyticPreprocessing_dbo.UAUCReport_Id] FOREIGN KEY ([Id]) REFERENCES [dbo].[UAUCReport] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalyticPreprocessing] ADD CONSTRAINT [FK_dbo.UAUCAnalyticPreprocessing_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalyticPreprocessing] ADD CONSTRAINT [FK_dbo.UAUCAnalyticPreprocessing_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCAnalytic]'
GO
ALTER TABLE [dbo].[UAUCAnalytic] ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.UAUCAnalyticZeto_PotentialZetoId] FOREIGN KEY ([PotentialZetoId]) REFERENCES [dbo].[UAUCAnalyticZeto] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalytic] ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.UAUCReport_Id] FOREIGN KEY ([Id]) REFERENCES [dbo].[UAUCReport] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalytic] ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalytic] ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCAnalyticZeto]'
GO
ALTER TABLE [dbo].[UAUCAnalyticZeto] ADD CONSTRAINT [FK_dbo.UAUCAnalyticZeto_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalyticZeto] ADD CONSTRAINT [FK_dbo.UAUCAnalyticZeto_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCIncident]'
GO
ALTER TABLE [dbo].[UAUCIncident] ADD CONSTRAINT [FK_dbo.UAUCIncident_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCIncident] ADD CONSTRAINT [FK_dbo.UAUCIncident_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCIncident] ADD CONSTRAINT [FK_dbo.UAUCIncident_dbo.MDEnterprise_OpuId] FOREIGN KEY ([OpuId]) REFERENCES [dbo].[MDEnterprise] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCReportChecklist]'
GO
ALTER TABLE [dbo].[UAUCReportChecklist] ADD CONSTRAINT [FK_dbo.UAUCReportChecklist_dbo.MDChecklist_ParentChecklistId] FOREIGN KEY ([ParentChecklistId]) REFERENCES [dbo].[MDChecklist] ([Id])
GO
ALTER TABLE [dbo].[UAUCReportChecklist] ADD CONSTRAINT [FK_dbo.UAUCReportChecklist_dbo.MDChecklist_ChecklistId] FOREIGN KEY ([ChecklistId]) REFERENCES [dbo].[MDChecklist] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCReport]'
GO
ALTER TABLE [dbo].[UAUCReport] ADD CONSTRAINT [FK_dbo.UAUCReport_dbo.MDEnterprise_BuId] FOREIGN KEY ([BuId]) REFERENCES [dbo].[MDEnterprise] ([Id])
GO
ALTER TABLE [dbo].[UAUCReport] ADD CONSTRAINT [FK_dbo.UAUCReport_dbo.MDEnterprise_MDEnterpriseId] FOREIGN KEY ([MDEnterpriseId]) REFERENCES [dbo].[MDEnterprise] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
COMMIT TRANSACTION
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
-- This statement writes to the SQL Server Log so SQL Monitor can show this deployment.
IF HAS_PERMS_BY_NAME(N'sys.xp_logevent', N'OBJECT', N'EXECUTE') = 1
BEGIN
    DECLARE @databaseName AS nvarchar(2048), @eventMessage AS nvarchar(2048)
    SET @databaseName = REPLACE(REPLACE(DB_NAME(), N'\', N'\\'), N'"', N'\"')
    SET @eventMessage = N'Redgate SQL Compare: { "deployment": { "description": "Redgate SQL Compare deployed to ' + @databaseName + N'", "database": "' + @databaseName + N'" }}'
    EXECUTE sys.xp_logevent 55000, @eventMessage
END
GO
DECLARE @Success AS BIT
SET @Success = 1
SET NOEXEC OFF
IF (@Success = 1) PRINT 'The database update succeeded'
ELSE BEGIN
	IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION
	PRINT 'The database update failed'
END
GO
