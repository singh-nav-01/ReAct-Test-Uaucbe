DECLARE @RootId UNIQUEIDENTIFIER
SET @RootId = (SELECT TOP 1 Id FROM dbo.MDLocationType WHERE Name='Root')

INSERT INTO dbo.MDLocation
(
    Id,
    Name,
    AcronymName,
    Description,
    [Order],
    IsOnShore,
    IsPerformanceReportRequired,
    IntegratedLocationId,
    LocationParentId,
    MDEnterpriseId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    LocationTypeId
)

SELECT NEWID(),
	e.Name,
	'',
	e.Name,
	1,
	1,
	1,
	NULL,
	NULL,
	e.Id,
	1,
	0,
	e.InsertedById,
	GETDATE(),
	e.UpdatedById,
	GETDATE(),
	@RootId
	FROM dbo.MDEnterprise e
	LEFT join dbo.MDLocation l ON l.MDEnterpriseId = e.Id
	WHERE l.MDEnterpriseId IS null