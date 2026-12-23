DECLARE @RoleId UNIQUEIDENTIFIER;
DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @PetcoTenantId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @PetcoTenantId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';


SELECT @RoleId = Id
FROM dbo.AspNetRoles
WHERE Name LIKE '%Endorser%';

--DELETE MDRoleGroupProperty;

--INSERT INTO dbo.MDRoleGroupProperty
--(
--    Id,
--    Name,
--    Description,
--    RoleId,
--    MDEnterpriseId,
--    MDLocationId,
--    IsActive,
--    IsDeleted,
--    InsertedById,
--    InsertedAt,
--    UpdatedById,
--    UpdatedAt
--)
--SELECT NEWID(),
--       l.Name + '_UAUC Endorser',
--       NULL,
--       @RoleId,
--       e.Id,
--       lu.LocationId,
--       1,
--       lu.IsDeleted,
--       @AdminId,
--       GETDATE(),
--       @AdminId,
--       GETDATE()
--FROM IP_Products_HSEOnline_Common_Production.dbo.LocationUser lu
--    JOIN IP_Products_HSEOnline_Common_Production.dbo.Location l
--        ON l.Id = lu.LocationId
--    JOIN dbo.MDEnterprise e
--        ON lu.TenantId = e.UhseTenantId
--WHERE lu.Type = 'UAUC_Observation_Endorser'
--      AND lu.Id IN
--          (
--              SELECT MAX(Id)
--              FROM IP_Products_HSEOnline_Common_Production.dbo.LocationUser WHERE l.IsDeleted = 0 AND l.IsActive = 1
--              GROUP BY LocationId
--          )
--ORDER BY l.Name;

INSERT INTO dbo.MDRoleGroupProperty
(
    Id,
    Name,
    Description,
    RoleId,
    MDEnterpriseId,
    MDLocationId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       l.Name + ' Endorser',
       l.Name + ' Endorser',
       @RoleId,
       l.MDEnterpriseId,
       l.Id,
       1,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM dbo.MDLocation l
WHERE l.MDEnterpriseId = @PetcoTenantId;


--SELECT RoleGroupPropertyId, UserId, COUNT(Id) FROM dbo.RoleGroupPropertyUserMapping
--WHERE IsDeleted = 0
--GROUP BY RoleGroupPropertyId, UserId
--HAVING COUNT(Id) > 1