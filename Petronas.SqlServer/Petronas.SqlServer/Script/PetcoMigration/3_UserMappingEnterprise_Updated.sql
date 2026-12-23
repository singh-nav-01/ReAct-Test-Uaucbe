DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @PetcoTenantId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @PetcoTenantId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';

INSERT INTO dbo.MDEnterpriseUserMapping
(
    Id,
    UserId,
    MDEnterpriseId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       uaucUser.Id,
       @PetcoTenantId,
       1,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_UAUC_Profile_PETCO.dbo.[User] u
    JOIN dbo.AspNetUsers uaucUser
        ON u.Emails = uaucUser.Email;





