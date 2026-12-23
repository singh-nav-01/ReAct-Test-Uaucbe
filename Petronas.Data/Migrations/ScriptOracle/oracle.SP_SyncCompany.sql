IF OBJECT_ID('[oracle].[SP_SyncCompany]', 'P') IS NOT NULL
	DROP PROC [oracle].[SP_SyncCompany];
GO

DROP TYPE IF EXISTS [oracle].[tblCompany];
GO

CREATE TYPE [oracle].[tblCompany] AS TABLE (
	[Id] [uniqueidentifier] NOT NULL
	,[Oid] [nvarchar](16) NULL
	,[Name] [nvarchar](255) NULL
	,[Description] [nvarchar](512) NULL
	,[IsDeleted] [bit] NOT NULL
	,[InsertedAt] [datetime] NOT NULL
	,[UpdatedAt] [datetime] NOT NULL
	)
GO

CREATE PROCEDURE [oracle].[SP_SyncCompany] @InputTable [oracle].[tblCompany] READONLY
AS
BEGIN
	TRUNCATE TABLE [oracle].[Company];

	INSERT INTO [oracle].[Company] (
		[Id]
		,[Oid]
		,[Name]
		,[Description]
		,[IsDeleted]
		,[InsertedAt]
		,[UpdatedAt]
		)
	SELECT [Id]
		,[Oid]
		,[Name]
		,[Description]
		,[IsDeleted]
		,[InsertedAt]
		,[UpdatedAt]
	FROM @InputTable IT
	--WHERE NOT EXISTS (
	--		SELECT TOP (1) [Oid]
	--		FROM [oracle].[Company] A
	--		WHERE A.[Oid] = IT.[Oid]
	--		);

	---- UPDATE
	--UPDATE SRC
	--SET [Name] = IT.[Name]
	--	,[Description] = IT.[Description]
	--	,[IsDeleted] = IT.[IsDeleted]
	--	,[InsertedAt] = IT.[InsertedAt]
	--	,[UpdatedAt] = IT.[UpdatedAt]
	--FROM [oracle].[Company] SRC
	--INNER JOIN @InputTable IT ON SRC.[Oid] = IT.[Oid]
	--WHERE SRC.[Name] != IT.[Name]
	--	OR SRC.[Description] != IT.[Description]
	--	OR SRC.[IsDeleted] != IT.[IsDeleted]
	--	OR SRC.[InsertedAt] != IT.[InsertedAt]
	--	OR SRC.[UpdatedAt] != IT.[UpdatedAt]
END
