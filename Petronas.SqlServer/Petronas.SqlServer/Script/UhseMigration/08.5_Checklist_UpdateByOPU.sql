USE HSSE_UAUC_20190625
go
SELECT UhseTenantId
INTO #TenantIds
FROM dbo.MDEnterprise
WHERE UhseTenantId <> '00000000-0000-0000-0000-000000000000'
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
    FROM HSSE_UAUC_20190625.dbo.MDEnterprise
    WHERE UhseTenantId = @TenantId;

    INSERT INTO HSSE_UAUC_20190625.dbo.MDCheckListEnterpriseMapping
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
    FROM HSSE_UAUC_20190625.dbo.MDChecklist c
    WHERE c.Id NOT IN
          (
              SELECT c.Id FROM dbo.MDChecklist C 
JOIN IP_Products_HSEOnline_Common_Production.dbo.UAUCChecklist UC 
ON c.Name = uc.Name COLLATE Latin1_General_CI_AI AND c.Type = uc.Type COLLATE Latin1_General_CI_AI
WHERE UC.TenantId = @TenantId AND UC.IsActive = 1
          );

    PRINT (@TenantId);
    DELETE #TenantIds
    WHERE UhseTenantId = @TenantId;
END;
DROP TABLE #TenantIds;
GO

SELECT * FROM  IP_Products_HSEOnline_Backoffice_Production.dbo.Tenant

SELECT c.Id, c.Name, c.Type FROM dbo.MDChecklist C 
JOIN IP_Products_HSEOnline_Common_Production.dbo.UAUCChecklist UC 
ON c.Name = uc.Name COLLATE Latin1_General_CI_AI AND c.Type = uc.Type COLLATE Latin1_General_CI_AI
WHERE UC.TenantId = 'E05E15EA-A7B7-491B-8E02-09FBA533A093'

--DELETE dbo.MDCheckListEnterpriseMapping

--SELECT * FROM IP_Products_HSEOnline_Backoffice_Production.dbo.Tenant
--WHERE TenantStatus = 'Active'