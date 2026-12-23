/*
Run this script on:

        ..UAUC_Prod_20190726    -  This database will be modified

to synchronize it with:

        ptsg-4uaucdb01.database.windows.net.HSSE_UAUC_20190716

You are recommended to back up your database before running this script

Script created by SQL Compare version 13.3.5.6244 from Red Gate Software Ltd at 7/27/2019 5:15:16 AM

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
PRINT N'Creating schemas'
GO
CREATE SCHEMA [HangFire]
AUTHORIZATION [dbo]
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
[BuId] [uniqueidentifier] NULL,
[LevelId] [uniqueidentifier] NULL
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
PRINT N'Creating index [IX_MDSWACategoryId] on [dbo].[UAUCReport]'
GO
CREATE NONCLUSTERED INDEX [IX_MDSWACategoryId] ON [dbo].[UAUCReport] ([MDSWACategoryId])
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
PRINT N'Creating [dbo].[MDMobileVersion]'
GO
CREATE TABLE [dbo].[MDMobileVersion]
(
[Id] [uniqueidentifier] NOT NULL,
[Platform] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Version] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Type] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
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
PRINT N'Creating primary key [PK_dbo.MDMobileVersion] on [dbo].[MDMobileVersion]'
GO
ALTER TABLE [dbo].[MDMobileVersion] ADD CONSTRAINT [PK_dbo.MDMobileVersion] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_InsertedById] on [dbo].[MDMobileVersion]'
GO
CREATE NONCLUSTERED INDEX [IX_InsertedById] ON [dbo].[MDMobileVersion] ([InsertedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_IsDeleted] on [dbo].[MDMobileVersion]'
GO
CREATE NONCLUSTERED INDEX [IX_IsDeleted] ON [dbo].[MDMobileVersion] ([IsDeleted])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_UpdatedById] on [dbo].[MDMobileVersion]'
GO
CREATE NONCLUSTERED INDEX [IX_UpdatedById] ON [dbo].[MDMobileVersion] ([UpdatedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Altering [dbo].[MDSWACategory]'
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
ALTER TABLE [dbo].[MDSWACategory] ADD
[ColorCode] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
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
PRINT N'Creating [dbo].[UAUCAnalyticRid]'
GO
CREATE TABLE [dbo].[UAUCAnalyticRid]
(
[Id] [uniqueidentifier] NOT NULL,
[ReportId] [uniqueidentifier] NOT NULL,
[Rid] [tinyint] NULL,
[IsDeleted] [bit] NOT NULL,
[InsertedById] [uniqueidentifier] NOT NULL,
[InsertedAt] [datetime] NOT NULL,
[UpdatedById] [uniqueidentifier] NOT NULL,
[UpdatedAt] [datetime] NOT NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_dbo.UAUCAnalyticRid] on [dbo].[UAUCAnalyticRid]'
GO
ALTER TABLE [dbo].[UAUCAnalyticRid] ADD CONSTRAINT [PK_dbo.UAUCAnalyticRid] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_InsertedById] on [dbo].[UAUCAnalyticRid]'
GO
CREATE NONCLUSTERED INDEX [IX_InsertedById] ON [dbo].[UAUCAnalyticRid] ([InsertedById])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_IsDeleted] on [dbo].[UAUCAnalyticRid]'
GO
CREATE NONCLUSTERED INDEX [IX_IsDeleted] ON [dbo].[UAUCAnalyticRid] ([IsDeleted])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_ReportId] on [dbo].[UAUCAnalyticRid]'
GO
CREATE NONCLUSTERED INDEX [IX_ReportId] ON [dbo].[UAUCAnalyticRid] ([ReportId])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_UpdatedById] on [dbo].[UAUCAnalyticRid]'
GO
CREATE NONCLUSTERED INDEX [IX_UpdatedById] ON [dbo].[UAUCAnalyticRid] ([UpdatedById])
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
PRINT N'Creating [HangFire].[Job]'
GO
CREATE TABLE [HangFire].[Job]
(
[Id] [bigint] NOT NULL IDENTITY(1, 1),
[StateId] [bigint] NULL,
[StateName] [nvarchar] (20) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[InvocationData] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Arguments] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[CreatedAt] [datetime] NOT NULL,
[ExpireAt] [datetime] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_Job] on [HangFire].[Job]'
GO
ALTER TABLE [HangFire].[Job] ADD CONSTRAINT [PK_HangFire_Job] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_Job_ExpireAt] on [HangFire].[Job]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_Job_ExpireAt] ON [HangFire].[Job] ([ExpireAt]) INCLUDE ([StateName]) WHERE ([ExpireAt] IS NOT NULL)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_Job_StateName] on [HangFire].[Job]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_Job_StateName] ON [HangFire].[Job] ([StateName]) WHERE ([StateName] IS NOT NULL)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[JobParameter]'
GO
CREATE TABLE [HangFire].[JobParameter]
(
[JobId] [bigint] NOT NULL,
[Name] [nvarchar] (40) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Value] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_JobParameter] on [HangFire].[JobParameter]'
GO
ALTER TABLE [HangFire].[JobParameter] ADD CONSTRAINT [PK_HangFire_JobParameter] PRIMARY KEY CLUSTERED  ([JobId], [Name])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[State]'
GO
CREATE TABLE [HangFire].[State]
(
[Id] [bigint] NOT NULL IDENTITY(1, 1),
[JobId] [bigint] NOT NULL,
[Name] [nvarchar] (20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Reason] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[CreatedAt] [datetime] NOT NULL,
[Data] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_State] on [HangFire].[State]'
GO
ALTER TABLE [HangFire].[State] ADD CONSTRAINT [PK_HangFire_State] PRIMARY KEY CLUSTERED  ([JobId], [Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[AggregatedCounter]'
GO
CREATE TABLE [HangFire].[AggregatedCounter]
(
[Key] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Value] [bigint] NOT NULL,
[ExpireAt] [datetime] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_CounterAggregated] on [HangFire].[AggregatedCounter]'
GO
ALTER TABLE [HangFire].[AggregatedCounter] ADD CONSTRAINT [PK_HangFire_CounterAggregated] PRIMARY KEY CLUSTERED  ([Key])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_AggregatedCounter_ExpireAt] on [HangFire].[AggregatedCounter]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_AggregatedCounter_ExpireAt] ON [HangFire].[AggregatedCounter] ([ExpireAt]) WHERE ([ExpireAt] IS NOT NULL)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[Counter]'
GO
CREATE TABLE [HangFire].[Counter]
(
[Key] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Value] [int] NOT NULL,
[ExpireAt] [datetime] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [CX_HangFire_Counter] on [HangFire].[Counter]'
GO
CREATE CLUSTERED INDEX [CX_HangFire_Counter] ON [HangFire].[Counter] ([Key])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[Hash]'
GO
CREATE TABLE [HangFire].[Hash]
(
[Key] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Field] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Value] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[ExpireAt] [datetime2] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_Hash] on [HangFire].[Hash]'
GO
ALTER TABLE [HangFire].[Hash] ADD CONSTRAINT [PK_HangFire_Hash] PRIMARY KEY CLUSTERED  ([Key], [Field])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_Hash_ExpireAt] on [HangFire].[Hash]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_Hash_ExpireAt] ON [HangFire].[Hash] ([ExpireAt]) WHERE ([ExpireAt] IS NOT NULL)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[JobQueue]'
GO
CREATE TABLE [HangFire].[JobQueue]
(
[Id] [int] NOT NULL IDENTITY(1, 1),
[JobId] [bigint] NOT NULL,
[Queue] [nvarchar] (50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[FetchedAt] [datetime] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_JobQueue] on [HangFire].[JobQueue]'
GO
ALTER TABLE [HangFire].[JobQueue] ADD CONSTRAINT [PK_HangFire_JobQueue] PRIMARY KEY CLUSTERED  ([Queue], [Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[List]'
GO
CREATE TABLE [HangFire].[List]
(
[Id] [bigint] NOT NULL IDENTITY(1, 1),
[Key] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Value] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[ExpireAt] [datetime] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_List] on [HangFire].[List]'
GO
ALTER TABLE [HangFire].[List] ADD CONSTRAINT [PK_HangFire_List] PRIMARY KEY CLUSTERED  ([Key], [Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_List_ExpireAt] on [HangFire].[List]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_List_ExpireAt] ON [HangFire].[List] ([ExpireAt]) WHERE ([ExpireAt] IS NOT NULL)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[Schema]'
GO
CREATE TABLE [HangFire].[Schema]
(
[Version] [int] NOT NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_Schema] on [HangFire].[Schema]'
GO
ALTER TABLE [HangFire].[Schema] ADD CONSTRAINT [PK_HangFire_Schema] PRIMARY KEY CLUSTERED  ([Version])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[Server]'
GO
CREATE TABLE [HangFire].[Server]
(
[Id] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Data] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[LastHeartbeat] [datetime] NOT NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_Server] on [HangFire].[Server]'
GO
ALTER TABLE [HangFire].[Server] ADD CONSTRAINT [PK_HangFire_Server] PRIMARY KEY CLUSTERED  ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_Server_LastHeartbeat] on [HangFire].[Server]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_Server_LastHeartbeat] ON [HangFire].[Server] ([LastHeartbeat])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [HangFire].[Set]'
GO
CREATE TABLE [HangFire].[Set]
(
[Key] [nvarchar] (100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[Score] [float] NOT NULL,
[Value] [nvarchar] (256) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
[ExpireAt] [datetime] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating primary key [PK_HangFire_Set] on [HangFire].[Set]'
GO
ALTER TABLE [HangFire].[Set] ADD CONSTRAINT [PK_HangFire_Set] PRIMARY KEY CLUSTERED  ([Key], [Value])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_Set_ExpireAt] on [HangFire].[Set]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_Set_ExpireAt] ON [HangFire].[Set] ([ExpireAt]) WHERE ([ExpireAt] IS NOT NULL)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating index [IX_HangFire_Set_Score] on [HangFire].[Set]'
GO
CREATE NONCLUSTERED INDEX [IX_HangFire_Set_Score] ON [HangFire].[Set] ([Key], [Score])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Creating [dbo].[UAUCAnalyticNR]'
GO
CREATE TABLE [dbo].[UAUCAnalyticNR]
(
[Id] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[IllnessInjury] [bit] NULL,
[FireExplosion] [bit] NULL,
[Lopc] [bit] NULL,
[PotentialZetoId] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Rid] [bigint] NULL,
[DescTranslated] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[WordCount] [bigint] NULL,
[ElementCount] [bigint] NULL,
[LocationModified] [bigint] NULL,
[SiteModified] [bigint] NULL,
[LocLvl3] [bigint] NULL,
[LocLvl4] [bigint] NULL,
[OpuName] [bigint] NULL,
[BussUnit] [bigint] NULL,
[IsDeleted] [bit] NULL,
[InsertedById] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[InsertedAt] [date] NULL,
[UpdatedById] [nvarchar] (max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[UpdatedAt] [date] NULL,
[PoorQuality] [bit] NULL,
[SubmittedDate] [date] NULL
)
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [HangFire].[JobParameter]'
GO
ALTER TABLE [HangFire].[JobParameter] WITH NOCHECK  ADD CONSTRAINT [FK_HangFire_JobParameter_Job] FOREIGN KEY ([JobId]) REFERENCES [HangFire].[Job] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [HangFire].[State]'
GO
ALTER TABLE [HangFire].[State] WITH NOCHECK  ADD CONSTRAINT [FK_HangFire_State_Job] FOREIGN KEY ([JobId]) REFERENCES [HangFire].[Job] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[ImportTemplateUploadHistories]'
GO
ALTER TABLE [dbo].[ImportTemplateUploadHistories] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.ImportTemplateUploadHistories_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[MDMobileVersion]'
GO
ALTER TABLE [dbo].[MDMobileVersion] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.MDMobileVersion_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[MDMobileVersion] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.MDMobileVersion_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCAnalyticPreprocessing]'
GO
ALTER TABLE [dbo].[UAUCAnalyticPreprocessing] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.UAUCAnalyticPreprocessing_dbo.UAUCReport_Id] FOREIGN KEY ([Id]) REFERENCES [dbo].[UAUCReport] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalyticPreprocessing] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.UAUCAnalyticPreprocessing_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalyticPreprocessing] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.UAUCAnalyticPreprocessing_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCAnalytic]'
GO
ALTER TABLE [dbo].[UAUCAnalytic] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.UAUCAnalyticZeto_PotentialZetoId] FOREIGN KEY ([PotentialZetoId]) REFERENCES [dbo].[UAUCAnalyticZeto] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalytic] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.UAUCReport_Id] FOREIGN KEY ([Id]) REFERENCES [dbo].[UAUCReport] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalytic] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalytic] WITH NOCHECK  ADD CONSTRAINT [FK_dbo.UAUCAnalytic_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
IF @@ERROR <> 0 SET NOEXEC ON
GO
PRINT N'Adding foreign keys to [dbo].[UAUCAnalyticRid]'
GO
ALTER TABLE [dbo].[UAUCAnalyticRid] ADD CONSTRAINT [FK_dbo.UAUCAnalyticRid_dbo.UAUCReport_ReportId] FOREIGN KEY ([ReportId]) REFERENCES [dbo].[UAUCReport] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalyticRid] ADD CONSTRAINT [FK_dbo.UAUCAnalyticRid_dbo.AspNetUsers_InsertedById] FOREIGN KEY ([InsertedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[UAUCAnalyticRid] ADD CONSTRAINT [FK_dbo.UAUCAnalyticRid_dbo.AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[AspNetUsers] ([Id])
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
ALTER TABLE [dbo].[UAUCReport] ADD CONSTRAINT [FK_dbo.UAUCReport_dbo.MDSWACategory_MDSWACategoryId] FOREIGN KEY ([MDSWACategoryId]) REFERENCES [dbo].[MDSWACategory] ([Id])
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
