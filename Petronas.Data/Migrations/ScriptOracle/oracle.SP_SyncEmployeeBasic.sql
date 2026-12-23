IF OBJECT_ID('[oracle].[SP_SyncEmployeeBasic]', 'P') IS NOT NULL
	DROP PROC [oracle].[SP_SyncEmployeeBasic];
GO

DROP TYPE IF EXISTS [oracle].[tblEmployeeBasic];
GO

CREATE TYPE [oracle].[tblEmployeeBasic] AS TABLE (
	[Id] [uniqueidentifier] NOT NULL
	,[Oid] [nvarchar](16) NULL
	,[Title] [nvarchar](255) NULL
	,[FirstName] [nvarchar](128) NULL
	,[LastName] [nvarchar](128) NULL
	,[MiddleName] [nvarchar](128) NULL
	,[FullName] [nvarchar](255) NULL
	,[ADUsername] [nvarchar](255) NULL
	,[Email] [nvarchar](255) NULL
	,[CompanyId] [nvarchar](16) NULL
	,[CompanyOid] [nvarchar](16) NULL
	,[CompanyName] [nvarchar](255) NULL
	,[OrgUnitId] [nvarchar](16) NULL
	,[OrgUnitOid] [nvarchar](16) NULL
	,[OrgUnitName] [nvarchar](255) NULL
	,[SuperiorId] [nvarchar](16) NULL
	,[SuperiorOid] [nvarchar](16) NULL
	,[SuperiorName] [nvarchar](255) NULL
	,[DivisionCode] [nvarchar](16) NULL
	,[DepartmentCode] [nvarchar](16) NULL
	,[PositionOid] [nvarchar](16) NULL
	,[PositionName] [nvarchar](255) NULL
	,[PhoneNo] [nvarchar](64) NULL
	,[IsDeleted] [bit] NOT NULL
	,[InsertedAt] [datetime] NOT NULL
	,[UpdatedAt] [datetime] NOT NULL
	)
GO

CREATE PROCEDURE [oracle].[SP_SyncEmployeeBasic] @InputTable [oracle].[tblEmployeeBasic] READONLY
AS
BEGIN
	TRUNCATE TABLE [oracle].[EmployeeBasic];

	INSERT INTO [oracle].[EmployeeBasic] (
		[Id]
		,[Oid]
		,[Title]
		,[FirstName]
		,[LastName]
		,[MiddleName]
		,[FullName]
		,[ADUsername]
		,[Email]
		,[CompanyId]
		,[CompanyOid]
		,[CompanyName]
		,[OrgUnitId]
		,[OrgUnitOid]
		,[OrgUnitName]
		,[SuperiorId]
		,[SuperiorOid]
		,[SuperiorName]
		,[DivisionCode]
		,[DepartmentCode]
		,[PositionOid]
		,[PositionName]
		,[PhoneNo]
		,[IsDeleted]
		,[InsertedAt]
		,[UpdatedAt]
		)
	SELECT [Id]
		,[Oid]
		,[Title]
		,[FirstName]
		,[LastName]
		,[MiddleName]
		,[FullName]
		,[ADUsername]
		,[Email]
		,[CompanyId]
		,[CompanyOid]
		,[CompanyName]
		,[OrgUnitId]
		,[OrgUnitOid]
		,[OrgUnitName]
		,[SuperiorId]
		,[SuperiorOid]
		,[SuperiorName]
		,[DivisionCode]
		,[DepartmentCode]
		,[PositionOid]
		,[PositionName]
		,[PhoneNo]
		,[IsDeleted]
		,[InsertedAt]
		,[UpdatedAt]
	FROM @InputTable IT
	--WHERE NOT EXISTS (
	--		SELECT TOP (1) [Oid]
	--		FROM [oracle].[EmployeeBasic] A
	--		WHERE A.[Oid] = IT.[Oid]
	--		);

	-- UPDATE
	--UPDATE SRC
	--SET [Title] = IT.[Title]
	--	,[FirstName] = IT.[FirstName]
	--	,[LastName] = IT.[LastName]
	--	,[MiddleName] = IT.[MiddleName]
	--	,[FullName] = IT.[FullName]
	--	,[ADUsername] = IT.[ADUsername]
	--	,[Email] = IT.[Email]
	--	,[CompanyId] = IT.[CompanyId]
	--	,[CompanyOid] = IT.[CompanyOid]
	--	,[CompanyName] = IT.[CompanyName]
	--	,[OrgUnitId] = IT.[OrgUnitId]
	--	,[OrgUnitOid] = IT.[OrgUnitOid]
	--	,[OrgUnitName] = IT.[OrgUnitName]
	--	,[SuperiorId] = IT.[SuperiorId]
	--	,[SuperiorOid] = IT.[SuperiorOid]
	--	,[SuperiorName] = IT.[SuperiorName]
	--	,[DivisionCode] = IT.[DivisionCode]
	--	,[DepartmentCode] = IT.[DepartmentCode]
	--	,[PositionOid] = IT.[PositionOid]
	--	,[PositionName] = IT.[PositionName]
	--	,[PhoneNo] = IT.[PhoneNo]
	--	,[IsDeleted] = IT.[IsDeleted]
	--	,[InsertedAt] = IT.[InsertedAt]
	--	,[UpdatedAt] = IT.[UpdatedAt]
	--FROM [oracle].[EmployeeBasic] SRC
	--INNER JOIN @InputTable IT ON SRC.[Oid] = IT.[Oid]
	--WHERE SRC.[Title] != IT.[Title]
	--	OR SRC.[FirstName] != IT.[FirstName]
	--	OR SRC.[LastName] != IT.[LastName]
	--	OR SRC.[MiddleName] != IT.[MiddleName]
	--	OR SRC.[FullName] != IT.[FullName]
	--	OR SRC.[ADUsername] != IT.[ADUsername]
	--	OR SRC.[Email] != IT.[Email]
	--	OR SRC.[CompanyId] != IT.[CompanyId]
	--	OR SRC.[CompanyOid] != IT.[CompanyOid]
	--	OR SRC.[CompanyName] != IT.[CompanyName]
	--	OR SRC.[OrgUnitId] != IT.[OrgUnitId]
	--	OR SRC.[OrgUnitOid] != IT.[OrgUnitOid]
	--	OR SRC.[OrgUnitName] != IT.[OrgUnitName]
	--	OR SRC.[SuperiorId] != IT.[SuperiorId]
	--	OR SRC.[SuperiorOid] != IT.[SuperiorOid]
	--	OR SRC.[SuperiorName] != IT.[SuperiorName]
	--	OR SRC.[DivisionCode] != IT.[DivisionCode]
	--	OR SRC.[DepartmentCode] != IT.[DepartmentCode]
	--	OR SRC.[PositionOid] != IT.[PositionOid]
	--	OR SRC.[PositionName] != IT.[PositionName]
	--	OR SRC.[PhoneNo] != IT.[PhoneNo]
	--	OR SRC.[IsDeleted] != IT.[IsDeleted]
	--	OR SRC.[InsertedAt] != IT.[InsertedAt]
	--	OR SRC.[UpdatedAt] != IT.[UpdatedAt]
END
