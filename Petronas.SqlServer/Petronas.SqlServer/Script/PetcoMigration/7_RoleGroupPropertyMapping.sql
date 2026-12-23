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
       u.Id,
       r.Id,
       1,
       lu.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_UAUC_Common_PETCO.dbo.LocationUser lu
     JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] u
        ON lu.UserId = u.Id
    JOIN dbo.AspNetUsers uaucUser
        ON u.Emails = uaucUser.Email
    JOIN dbo.MDRoleGroupProperty r
        ON lu.LocationId = r.MDLocationId
           AND r.RoleId = @RoleId
WHERE lu.Type = 'UAUC_Observation_Endorser';

--SELECT *
--FROM UHSE_COMMON_Backup_201809022.dbo.LocationUser
--WHERE Type = 'UAUC_Observation_Endorser';