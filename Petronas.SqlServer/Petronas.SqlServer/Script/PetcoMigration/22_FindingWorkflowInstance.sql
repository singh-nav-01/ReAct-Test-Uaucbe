DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @WorkflowConfigurationId = Id
FROM dbo.WorkflowConfiguration
WHERE Name LIKE '%UAUC Finding%';

--SELECT * FROM dbo.WorkflowState WHERE WorkflowConfigurationId = 'A19E385F-A3F6-4BCF-824B-B0383723F383'

INSERT INTO dbo.WorkflowInstance
(
    Id,
    RecordId,
    WorkflowStateId,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT f.WorkflowInstanceId,
       --COUNT(*)
       f.Id,
       ws.Id,
       0,
       '00000000-0000-0000-0000-000000000000',
       GETDATE(),
       '00000000-0000-0000-0000-000000000000',
       GETDATE()
FROM dbo.Finding f
	JOIN dbo.UAUCReport r
		ON r.Id = f.UAUCReportId
			AND r.MDEnterpriseId = '981EC883-03BD-472A-8F55-57C8BD37BA43'
    JOIN dbo.WorkflowState ws
        ON f.Status = ws.InternalName
WHERE ws.WorkflowConfigurationId = '7CF46734-D99A-4A0F-B007-B69A18FD77CC'
      AND f.WorkflowInstanceId != '00000000-0000-0000-0000-000000000000'
	  AND f.WorkflowInstanceId NOT IN(
		SELECT Id FROM dbo.WorkflowInstance
	  )
