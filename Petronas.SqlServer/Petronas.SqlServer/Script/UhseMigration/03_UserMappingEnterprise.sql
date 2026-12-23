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
       u.Id,
       e.Id,
       1,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_HSEOnline_Profile_Production_20190628.dbo.[User] u
    JOIN dbo.MDEnterprise e
        ON u.TenantId = e.UhseTenantId
WHERE u.Id IN
      (
          SELECT Id FROM dbo.AspNetUsers
      );

