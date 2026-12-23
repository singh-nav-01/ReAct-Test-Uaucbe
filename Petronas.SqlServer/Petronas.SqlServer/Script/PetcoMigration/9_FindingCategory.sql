DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';

INSERT INTO dbo.MDFindingCategory
(
    Id,
    Name,
    Description,
    IsActive,
    RequireLeastOneActionItem,
    ForOtherModules,
    Sequence,
    ForUAUC,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    MDEnterpriseId
)
SELECT NEWID(),
       f.Name,
       f.Description,
       f.IsActive,
       f.RequireLeastOneActionItem,
       f.ForOtherModules,
       f.Sequence,
       f.ForUAUC,
       f.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       @MdEnterPriseId
FROM IP_Products_UAUC_Common_PETCO.dbo.FindingCategory f
    JOIN
    (
        SELECT MAX(UpdatedAt) [MaxUpdated],
               Name
        FROM IP_Products_UAUC_Common_PETCO.dbo.FindingCategory
        GROUP BY Name
    ) findingGroup
        ON f.Name = findingGroup.Name COLLATE SQL_Latin1_General_CP1_CI_AS
           AND f.UpdatedAt = findingGroup.MaxUpdated
WHERE f.Name NOT IN
(
	SELECT Name FROM dbo.MDFindingCategory
)