DECLARE @AdminId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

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
       e.Id,
       1,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_HSEOnline_Profile_Production.dbo.[User] u
    JOIN dbo.AspNetUsers uaucUser
        ON u.Emails = uaucUser.Email
    JOIN dbo.MDEnterprise e
        ON u.TenantId = e.UhseTenantId;

		


