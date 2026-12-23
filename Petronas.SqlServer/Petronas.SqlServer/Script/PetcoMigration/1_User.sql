DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @CredentialId UNIQUEIDENTIFIER;

SELECT @CredentialId = Id
FROM dbo.CredentialSource
WHERE DomainName LIKE '%PETRONAS%';

--SELECT * FROM dbo.CredentialSource WHERE DomainName LIKE '%PETRONAS%'

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

INSERT INTO dbo.AspNetUsers
(
    Id,
    FirstName,
    LastName,
    DisplayName,
    LastLoginDate,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    Email,
    EmailConfirmed,
    PhoneNumber,
    PhoneNumberConfirmed,
    TwoFactorEnabled,
    LockoutEnabled,
    AccessFailedCount,
    UserName,
    Pin,
    SuperiorLevel1,
    CredentialSourceId
)
SELECT m1.Id,                            --UserId
       m1.FirstName,                     --FirstName
       m1.LastName,                      --LastName
       m1.FirstName + ' ' + m1.LastName, --DisplayName
       m1.LastLoginDate,                 --LastLoginDate
       (
           SELECT CAST(CASE WHEN m1.IsDeleted = 1 THEN 0 ELSE 1 END AS BIT)
       ),                                --IsActive
       m1.IsDeleted,                     -- IsDeleted
       @AdminId,                         --InsertedBy
       m1.InsertedAt,                    -- InsertedAt,
       @AdminId,                         -- UpdatedBy
       m1.UpdatedAt,                     --UpdatedAt
       m1.Emails,                        --Emails
       0,                                -- EmailConfirmed
       m1.ContactNumber,                 -- PhoneNumber
       0,                                -- PhoneNumberConfirmed
       0,                                --TowFactorEnabled
       0,                                --LockoutEnabled
       0,                                --AccessFailedCount
       CASE
           WHEN m1.CredentialSource = 'Database' THEN
       (RIGHT(m1.UserName, LEN(m1.UserName) - CHARINDEX('\', m1.UserName)))
           ELSE
       ('PETRONAS\' + RIGHT(m1.UserName, LEN(m1.UserName) - CHARINDEX('\', m1.UserName)))
       END,
                                         --RIGHT(m1.UserName, LEN(m1.UserName) - CHARINDEX('\', m1.UserName)), --UserName
       NULL,                             --Pin
       NULL,                             --SuperiorLevel1
       @CredentialId
FROM IP_Products_UAUC_Profile_PETCO.dbo.[User] m1
WHERE m1.TenantId = '715DC62C-B307-4D45-9D8E-A2297DF5F5D8'
      AND NOT EXISTS
(
    SELECT 1 FROM dbo.AspNetUsers WHERE m1.Emails = Email
);

