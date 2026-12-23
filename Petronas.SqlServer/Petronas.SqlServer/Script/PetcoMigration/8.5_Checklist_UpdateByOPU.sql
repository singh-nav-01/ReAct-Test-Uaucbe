SELECT UhseTenantId
INTO #TenantIds
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';
--WHERE TenantStatus = 'Active';
DECLARE @TenantId UNIQUEIDENTIFIER;
DECLARE @MdEnterpriseId UNIQUEIDENTIFIER;

WHILE EXISTS (SELECT * FROM #TenantIds)
BEGIN
    SELECT TOP 1
           @TenantId = UhseTenantId
    FROM #TenantIds
    ORDER BY UhseTenantId ASC;

    SELECT @MdEnterpriseId = Id
    FROM dbo.MDEnterprise
    WHERE UhseTenantId = @TenantId;

    INSERT INTO dbo.MDCheckListEnterpriseMapping
    (
        Id,
        Name,
        MDEnterpriseId,
        CheckListId,
        IsActive,
        IsDeleted,
        InsertedById,
        InsertedAt,
        UpdatedById,
        UpdatedAt,
        Action
    )
    SELECT NEWID(),
           NULL,
           @MdEnterpriseId,
           c.Id,
           1,
           0,
           c.InsertedById,
           GETDATE(),
           c.UpdatedById,
           GETDATE(),
           'Inactive'
    FROM dbo.MDChecklist c
    WHERE c.Id NOT IN
          (
              SELECT C.Id
              FROM dbo.MDChecklist C
                  JOIN IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist UC
                      ON C.Name = UC.Name COLLATE Latin1_General_CI_AI
                         AND C.Type = UC.Type COLLATE Latin1_General_CI_AI
              WHERE UC.TenantId = @TenantId
                    AND UC.IsActive = 1
          );

    PRINT (@TenantId);
    DELETE #TenantIds
    WHERE UhseTenantId = @TenantId;
END;
DROP TABLE #TenantIds;
GO

--SELECT * FROM  IP_Products_UAUC_Backoffice_PETCO.dbo.Tenant

--SELECT c.Id, c.Name, c.Type FROM dbo.MDChecklist C 
--JOIN IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist UC 
--ON c.Name = uc.Name COLLATE Latin1_General_CI_AI AND c.Type = uc.Type COLLATE Latin1_General_CI_AI
--WHERE UC.TenantId = '715DC62C-B307-4D45-9D8E-A2297DF5F5D8'

--DELETE dbo.MDCheckListEnterpriseMapping

--SELECT * FROM IP_Products_HSEOnline_Backoffice_Production.dbo.Tenant
--WHERE TenantStatus = 'Active'

SELECT *
FROM dbo.MDEnterprise
WHERE Name LIKE '%petco%';