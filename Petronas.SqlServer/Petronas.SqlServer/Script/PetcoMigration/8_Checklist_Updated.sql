DECLARE @GroupId UNIQUEIDENTIFIER;
DECLARE @AdminId UNIQUEIDENTIFIER;

SELECT @GroupId = Id
FROM dbo.MDEnterprise
WHERE EnterpriseParentId IS NULL;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

--PRINT @GroupId;
--DELETE dbo.MDCheckListEnterpriseMapping
--DELETE dbo.MDChecklist

INSERT INTO dbo.MDChecklist	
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
    Type,
    ParentId,
    MDEnterpriseId
)
SELECT NEWID(),
       u.Name,
       u.Description,
       u.IsActive,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       u.Type,
       NULL,
       @GroupId
FROM
(
    SELECT *
    FROM IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist
    WHERE IsDeleted = 0 AND ParentId IS NULL 
) u
    LEFT JOIN
    (
        SELECT *
        FROM IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist
        WHERE IsDeleted = 0 AND ParentId IS NULL 
    ) u2
        ON u.Name = u2.Name AND u.Type = u2.Type
           AND u.Id > u2.Id
WHERE u2.Id IS NULL
      AND u.ParentId IS NULL
	  AND u.Name NOT IN 
	  (
		SElECT NAME FROM dbo.MDChecklist
	  )

INSERT INTO dbo.MDChecklist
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
    Type,
    ParentId,
    MDEnterpriseId
)
SELECT NEWID(),
       u.Name,
       u.Description,
       u.IsActive,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       u.Type,
       c.Id,
       @GroupId
FROM
(
    SELECT *
    FROM IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist
    WHERE IsDeleted = 0 AND ParentId IS NOT NULL 
) u
    LEFT JOIN
    (
        SELECT *
        FROM IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist
        WHERE IsDeleted = 0 AND ParentId IS NOT NULL 
    ) u2
        ON u.Name = u2.Name AND U.Type = U2.Type
           AND u.Id > u2.Id
    JOIN IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist u3
        ON u.ParentId = u3.Id
    JOIN dbo.MDChecklist c
        ON c.Name = u3.Name COLLATE Latin1_General_CI_AS
WHERE u2.Id IS NULL
      AND u.ParentId IS NOT NULL
	  AND u.Name NOT IN 
	  (
		SElECT NAME FROM dbo.MDChecklist
	  )