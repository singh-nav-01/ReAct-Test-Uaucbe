DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';

UPDATE dbo.MDLocation 
SET LocationTypeId = '4A7905B0-9ACA-4FBD-A098-D1D1C10EF924'
where LocationTypeId = 'E2E8FD26-F388-49F1-9077-A0398C21C02B'

DELETE dbo.MDLocationType where Id = 'E2E8FD26-F388-49F1-9077-A0398C21C02B'

INSERT INTO dbo.MDLocationType
(
    Id,
    Name,
    Description,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    MDEnterpriseId
)
SELECT NEWID(),
       lt.Name,
       lt.Description,
       lt.IsActive,
       lt.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       @MdEnterPriseId
FROM IP_Products_UAUC_Common_PETCO.dbo.LocationType lt
    LEFT JOIN IP_Products_UAUC_Common_PETCO.dbo.LocationType lt2
        ON (
               lt.Name = lt2.Name
               AND lt.Id < lt2.Id
           )
WHERE lt2.Id IS NULL
AND lt.Name NOT IN
(
	SELECT Name FROM dbo.MDLocationType
)
