DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';

--SELECT * FROM dbo.MDLocation
--WHERE Id = '4f3f50b6-db0c-4334-9ad3-003e784c32a0'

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
SELECT l.Id,
       l.Name,
       '',
       l.Description,
       0,
       l.IsOnShore,
       0,
       NULL,
       l.ParentLocationId,
       e.Id,
       l.IsActive,
       l.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       uaucLt.Id
FROM IP_Products_HSEOnline_Common_Production.dbo.Location l
    JOIN IP_Products_HSEOnline_Common_Production.dbo.LocationType lt
        ON l.LocationTypeId = lt.Id
    JOIN dbo.MDLocationType uaucLt
        ON lt.Name = uaucLt.Name COLLATE SQL_Latin1_General_CP1_CI_AS
    JOIN dbo.MDEnterprise e
        ON l.TenantId = e.UhseTenantId
WHERE uaucLt.Id != 'E2E8FD26-F388-49F1-9077-A0398C21C02B';


--SELECT Name FROM dbo.MDLocationType
--WHERE Id IN ('E2E8FD26-F388-49F1-9077-A0398C21C02B','2B5A7E52-AACD-4AF6-B0C5-BA0B09699F60')

--SELECT * FROM dbo.MDLocationType