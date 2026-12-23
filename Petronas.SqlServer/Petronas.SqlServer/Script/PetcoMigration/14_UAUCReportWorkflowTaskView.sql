DECLARE @AdminId UNIQUEIDENTIFIER;
--DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

INSERT INTO dbo.WorkflowTaskView
(
    Id,
    TaskInternalName,
    ViewedRecordId,
    RecordId,
    Url,
    RequireAction,
    Title,
    [From],
    RecordStatus,
    ReferenceNo,
    DueDate,
    Status,
    MDEnterpriseId,
    WorkflowName,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT wit.Id,
       NULL,
       wi.RecordId,
       wi.RecordId,
       '//web/uauc-report/details/' + CAST(wi.RecordId AS NVARCHAR(MAX)),
       wit.RequiredAction,
       wit.Title,
       wit.[From],
       r.Status,
       r.ReportNo,
       null,
       wit.TaskStatus,
       r.MDEnterpriseId,
       'UAUC Report',
       wit.IsDeleted,
       @AdminId,
       wit.InsertedAt,
       @AdminId,
       wit.UpdatedAt
FROM IP_Products_UAUC_Common_PETCO.dbo.WorkflowInstanceTask wit
    JOIN dbo.WorkflowInstance wi
        ON wi.Id = wit.WorkflowInstanceId
    JOIN dbo.UAUCReport r
        ON r.WorkflowInstanceId = wi.Id
WHERE wit.Id NOT IN (
			SElECT Id FROM dbo.WorkflowTaskView
		)