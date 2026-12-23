DECLARE @AdminId UNIQUEIDENTIFIER;
--DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

INSERT INTO dbo.WorkflowTaskViewAuthorize
(
    Id,
    WorkflowTaskViewId,
    UserId,
    RoleId,
    IsSendToRole,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT tu.Id,
       tu.WorkflowInstanceTaskId,
       tu.UserId,
       NULL,
       0,
       tu.IsDeleted,
       @AdminId,
       tu.InsertedAt,
       @AdminId,
       tu.UpdatedAt
FROM IP_Products_HSEOnline_Common_Production_Recognition.dbo.WorkflowInstanceTaskAuthorizeUser tu;
