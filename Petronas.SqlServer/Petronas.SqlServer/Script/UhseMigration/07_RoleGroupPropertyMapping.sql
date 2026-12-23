DECLARE @RoleId UNIQUEIDENTIFIER;
DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';


SELECT @RoleId = Id
FROM dbo.AspNetRoles
WHERE Name LIKE '%Endorser%';

DELETE RoleGroupPropertyUserMapping;

INSERT INTO dbo.RoleGroupPropertyUserMapping
(
    Id,
    UserId,
    RoleGroupPropertyId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       uaucUser.Id,
       r.Id,
       1,
       lu.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_HSEOnline_Common_Production_3.dbo.LocationUser lu
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.[User] u
        ON lu.UserId = u.Id
    JOIN dbo.AspNetUsers uaucUser
        ON u.Emails = uaucUser.Email
    JOIN dbo.MDRoleGroupProperty r
        ON lu.LocationId = r.MDLocationId
           AND r.RoleId = @RoleId
WHERE lu.Type = 'UAUC_Observation_Endorser';

--SELECT LocationId, UserId, COUNT(Id) FROM IP_Products_HSEOnline_Common_Production_3.dbo.LocationUser
--WHERE Type = 'UAUC_Observation_Endorser' AND IsDeleted = 0
--GROUP BY LocationId, UserId
--HAVING COUNT(Id) > 1

--SELECT *
--FROM UHSE_COMMON_Backup_201809022.dbo.LocationUser
--WHERE Type = 'UAUC_Observation_Endorser';