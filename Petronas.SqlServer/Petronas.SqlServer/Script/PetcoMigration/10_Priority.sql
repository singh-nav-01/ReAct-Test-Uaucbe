DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';

INSERT INTO dbo.Priority
(
    Id,
    Name,
    Description,
    Status,
    iHSE,
    iHSEValue,
    iHSEName,
    Duration,
    DurationCategory,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    MDEnterpriseId
)
SELECT NEWID(),
       p.Name,
       p.Description,
       p.Status,
       p.iHSE,
       p.iHSEValue,
       p.iHSEName,
       p.Duration,
       p.DurationCategory,
       1,
       p.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       @MdEnterPriseId
FROM IP_Products_UAUC_Common_PETCO.dbo.Priority p
    JOIN
    (
        SELECT MAX(UpdatedAt) [MaxUpdated],
               Name
        FROM IP_Products_UAUC_Common_PETCO.dbo.Priority
        GROUP BY Name
    ) priorityGroup
        ON p.Name = priorityGroup.Name COLLATE SQL_Latin1_General_CP1_CI_AS
           AND p.UpdatedAt = priorityGroup.MaxUpdated
WHERE p.Name NOT IN
(
	SElECT Name FROM dbo.Priority
)