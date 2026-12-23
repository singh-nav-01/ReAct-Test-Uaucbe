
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
       '00000000-0000-0000-0000-000000000000',
       tu.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       tu.UpdatedAt
FROM IP_Products_HSEOnline_Common_Production.dbo.WorkflowInstanceTaskAuthorizeUser tu
WHERE tu.Id NOT IN (
			SELECT Id FROM dbo.WorkflowTaskViewAuthorize
		)
	AND	tu.UserId IN(
		SElECT Id FROM dbo.AspNetUsers
	)
	AND tu.WorkflowInstanceTaskId in (
		SELECT Id FROM dbo.WorkflowTaskView
	)
