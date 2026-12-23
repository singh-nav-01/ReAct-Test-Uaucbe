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
       '//web/uauc-report/details/' + CAST(u.Id AS NVARCHAR(MAX)),
       wit.RequiredAction,
       wit.Title,
       wit.[From],
       r.Status,
       wit.ReferenceNumber,
       wit.DueDate,
       wit.TaskStatus,
       r.MDEnterpriseId,
       'UAUC Finding',
       wit.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       wit.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       wit.UpdatedAt
FROM IP_Products_HSEOnline_Common_Production.dbo.WorkflowInstanceTask wit
    JOIN dbo.WorkflowInstance wi
        ON wi.Id = wit.WorkflowInstanceId
    JOIN dbo.Finding r
        ON r.WorkflowInstanceId = wi.Id
    JOIN dbo.UAUCReport u
        ON r.UAUCReportId = u.Id
--WHERE wit.Id = '01bd83ca-7659-4b0b-ad4e-29314f17a37f'

WHERE wit.WorkflowInstanceId <> '00000000-0000-0000-0000-000000000000'
      AND wit.Id NOT IN
          (
              SELECT Id FROM dbo.WorkflowTaskView
          );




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
       '//web/uauc-report/details/' + CAST(ai.UAUCReportId AS NVARCHAR(MAX)),
       wit.RequiredAction,
       wit.Title,
       wit.[From],
       ai.Status,
       wit.ReferenceNumber,
       wit.DueDate,
       wit.TaskStatus,
       ai.MDEnterpriseId,
       'UAUC ActionItem',
       wit.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       wit.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       wit.UpdatedAt
FROM IP_Products_HSEOnline_Common_Production.dbo.WorkflowInstanceTask wit
    JOIN dbo.WorkflowInstance wi
        ON wi.Id = wit.WorkflowInstanceId
    JOIN dbo.ActionItem ai
        ON ai.WorkflowInstanceId = wi.Id
--JOIN dbo.UAUCReport u
--    ON ai.UAUCReportId = u.Id
--WHERE wit.Id = '01bd83ca-7659-4b0b-ad4e-29314f17a37f'

WHERE wit.WorkflowInstanceId <> '00000000-0000-0000-0000-000000000000'
      AND wit.Id NOT IN
          (
              SELECT Id FROM dbo.WorkflowTaskView
          );

