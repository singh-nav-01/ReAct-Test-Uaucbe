IF OBJECT_ID('[oracle].[SP_SyncOrganizationUnit]', 'P') IS NOT NULL
	DROP PROC [oracle].[SP_SyncOrganizationUnit];
GO

DROP TYPE IF EXISTS [oracle].[tblOrganizationUnit];
GO

CREATE TYPE [oracle].[tblOrganizationUnit] AS TABLE (
	[Id] [uniqueidentifier] NOT NULL
	,[Oid] [nvarchar](16) NULL
	,[Name] [nvarchar](255) NULL
	,[Description] [nvarchar](512) NULL
	,[Attributes] [nvarchar](64) NULL
	,[IsDeleted] [bit] NOT NULL
	,[InsertedAt] [datetime] NOT NULL
	,[UpdatedAt] [datetime] NOT NULL
	)
GO

CREATE PROCEDURE [oracle].[SP_SyncOrganizationUnit] @InputTable [oracle].[tblOrganizationUnit] READONLY
AS
BEGIN
	TRUNCATE TABLE [oracle].[OrganizationUnit];

	INSERT INTO [oracle].[OrganizationUnit] (
		[Id]
		,[Oid]
		,[Name]
		,[Description]
		,[Attributes]
		,[IsDeleted]
		,[InsertedAt]
		,[UpdatedAt]
		)
	SELECT [Id]
		,[Oid]
		,[Name]
		,[Description]
		,[Attributes]
		,[IsDeleted]
		,[InsertedAt]
		,[UpdatedAt]
	FROM @InputTable IT
	--WHERE NOT EXISTS (
	--		SELECT TOP (1) [Oid]
	--		FROM [oracle].[OrganizationUnit] A
	--		WHERE A.[Oid] = IT.[Oid]
	--		);

	---- UPDATE
	--UPDATE SRC
	--SET [Name] = IT.[Name]
	--	,[Description] = IT.[Description]
	--	,[Attributes] = IT.[Attributes]
	--	,[IsDeleted] = IT.[IsDeleted]
	--	,[InsertedAt] = IT.[InsertedAt]
	--	,[UpdatedAt] = IT.[UpdatedAt]
	--FROM [oracle].[OrganizationUnit] SRC
	--INNER JOIN @InputTable IT ON SRC.[Oid] = IT.[Oid]
	--WHERE SRC.[Name] != IT.[Name]
	--	OR SRC.[Description] != IT.[Description]
	--	OR SRC.[Attributes] != IT.[Attributes]
	--	OR SRC.[IsDeleted] != IT.[IsDeleted]
	--	OR SRC.[InsertedAt] != IT.[InsertedAt]
	--	OR SRC.[UpdatedAt] != IT.[UpdatedAt]
END
