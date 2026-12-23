DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @WorkflowConfigurationId = Id
FROM dbo.WorkflowConfiguration
WHERE Name LIKE '%UAUC Report%';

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
SELECT r.WorkflowInstanceId,
       --COUNT(*)
       r.Id,
       ws.Id,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM dbo.UAUCReport r
    JOIN dbo.WorkflowState ws
        ON r.Status = ws.InternalName
WHERE ws.WorkflowConfigurationId = @WorkflowConfigurationId
      AND r.WorkflowInstanceId != '00000000-0000-0000-0000-000000000000'
	  AND r.WorkflowInstanceId NOT IN(
		SELECT Id FROM dbo.WorkflowInstance
	  )

