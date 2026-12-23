DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';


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
FROM IP_Products_HSEOnline_Common_Production.dbo.LocationType lt
    LEFT JOIN IP_Products_HSEOnline_Common_Production.dbo.LocationType lt2
        ON (
               lt.Name = lt2.Name
               AND lt.Id < lt2.Id
           )
WHERE lt2.Id IS NULL;

--SELECT NEWID(), lt.Name, lt.Description, lt.IsActive, lt.IsDeleted FROM UHSE_COMMON_Backup_201809022.dbo.LocationType lt




--SELECT * FROM dbo.MDLocationType