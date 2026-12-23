DECLARE @AdminId UNIQUEIDENTIFIER;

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
    SuperiorLevel1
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
       NULL                              --SuperiorLevel1

FROM IP_Products_HSEOnline_Profile_Production_20190628.dbo.[User] m1
    LEFT JOIN IP_Products_HSEOnline_Profile_Production_20190628.dbo.[User] m2
        ON (
               m1.Emails = m2.Emails
               AND m1.Id < m2.Id
           )
WHERE m1.IsDeleted = 0
      --AND m1.LastLoginDate IS NOT NULL
      --AND m1.UserStatus = 'Active'
      AND m2.Id IS NULL
      AND
      (
          m1.IsLockedOut = 0
          OR m2.IsLockedOut = 0
      ) AND m1.Id != '00000000-0000-0000-0000-000000000000';

	  --SELECT * FROM IP_Products_HSEOnline_Profile_Production.dbo.[User]
	  --WHERE Id = '00902f3a-8e26-4d3f-9ab9-c6e73df3235b'
	  