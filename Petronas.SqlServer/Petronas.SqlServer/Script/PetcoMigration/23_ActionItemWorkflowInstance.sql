DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @WorkflowConfigurationId = Id
FROM dbo.WorkflowConfiguration
WHERE Name LIKE '%UAUC ActionItem%';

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
SELECT ai.WorkflowInstanceId,
       --COUNT(*)
       ai.Id,
       ws.Id,
       0,
       '00000000-0000-0000-0000-000000000000',
       GETDATE(),
       '00000000-0000-0000-0000-000000000000',
       GETDATE()
FROM dbo.ActionItem ai
	JOIN dbo.Finding f
		ON f.Id = ai.FindingId
	JOIN dbo.UAUCReport r
		ON r.Id = f.UAUCReportId
			AND r.MDEnterpriseId = '981EC883-03BD-472A-8F55-57C8BD37BA43'
    JOIN dbo.WorkflowState ws
        ON ai.Status = ws.InternalName
WHERE ws.WorkflowConfigurationId = '27D197BA-C58E-495C-A0B9-31C8F28B6A73'
      AND ai.WorkflowInstanceId != '00000000-0000-0000-0000-000000000000'
	  AND ai.WorkflowInstanceId NOT IN(
		SELECT Id FROM dbo.WorkflowInstance
	  )