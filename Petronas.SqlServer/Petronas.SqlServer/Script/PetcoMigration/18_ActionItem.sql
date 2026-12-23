IF (OBJECT_ID('tempdb..#TempUser') IS NOT NULL)
BEGIN
    DROP TABLE #TempUser;
END;


SELECT u.Email,
       Id
INTO #TempUser
FROM dbo.AspNetUsers u
    JOIN
    (
        SELECT Email,
               MAX(LastLoginDate) [LastLoginDate]
        FROM dbo.AspNetUsers
        GROUP BY Email
    ) u2
        ON u.Email = u2.Email
           AND u.LastLoginDate = u2.[LastLoginDate];

INSERT INTO dbo.ActionItem
(
    Id,
    RunningNumber,
    FindingId,
    UAUCReportId,
    ActionDescription,
    ActionTypeId,
    Recommendation,
    ShareToExternalLocation,
    ShareToInternalLocation,
    PriorityId,
    DueDate,
    RevisedDueDate,
    ActionParty,
    OtherActionParties,
    ReassignedActionParty,
    ReassignmentApprover,
    ActionVerifier,
    CompletionStatusId,
    CompletionRemark,
    CompletionDate,
    SubmittedBy,
    SubmittedDate,
    HasApprovedRevisedDueDate,
    PreStateId,
    WorkflowInstanceId,
    IsVerified,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    ActionPartyId,
    ReassignedActionPartyId,
    ActionVerifierId,
    MDEnterpriseId,
    ReassignmentApproverId,
    Status
)
SELECT ai.Id,
       ai.RunningNumber,
       ai.FindingId,
       ai.UAUCReportId,
       ai.ActionDescription,
       uaucEi.Id,
       ai.Recommendation,
       ai.ShareToExternalLocation,
       ai.ShareToInternalLocation,
       p.Id,
       ai.DueDate,
       ai.RevisedDueDate,
       actionParty.UserName,
       ai.OtherActionParties,
       reassigneActionParty.UserName,
       approver.UserName,
       actionVerifier.UserName,
       uaucEi2.Id,
       ai.CompletionRemark,
       ai.CompletionDate,
       u.Id,
       ai.SubmittedDate,
       ai.HasApprovedRevisedDueDate,
       CASE
           WHEN u3.Id IS NULL THEN
               '00000000-0000-0000-0000-000000000000'
           ELSE
               u3.Id
       END,
       ai.WorkflowInstanceId,
       ai.IsVerified,
       ai.IsDeleted,
       CASE
           WHEN u.Id IS NULL THEN
               '00000000-0000-0000-0000-000000000000'
           ELSE
               u.Id
       END,
       ai.InsertedAt,
       CASE
           WHEN u2.Id IS NULL THEN
               '00000000-0000-0000-0000-000000000000'
           ELSE
               u2.Id
       END,
       ai.UpdatedAt,
       actionParty.Id,
       reassigneActionParty.Id,
       actionVerifier.Id,
       e.Id,
       approver.Id,
       ai.Status
FROM IP_Products_HSEOnline_UAUC_Production.dbo.ActionItem ai
    LEFT JOIN IP_Products_HSEOnline_Common_Production.dbo.EnumerationItem actionType
        ON ai.ActionTypeId = actionType.Id
    JOIN dbo.MDEnterprise e
        ON ai.TenantId = e.UhseTenantId
    JOIN dbo.EnumerationItem uaucEi
        ON actionType.Name = uaucEi.Name COLLATE Latin1_General_CI_AI
    LEFT JOIN IP_Products_HSEOnline_Common_Production.dbo.Priority hseP
        ON hseP.Id = ai.PriorityId
    JOIN dbo.Priority p
        ON hseP.Name = p.Name COLLATE Latin1_General_CI_AI
    LEFT JOIN IP_Products_HSEOnline_Common_Production.dbo.EnumerationItem completionStatus
        ON completionStatus.Id = ai.CompletionStatusId
    JOIN dbo.EnumerationItem uaucEi2
        ON uaucEi2.Name = completionStatus.Name COLLATE Latin1_General_CI_AI
    LEFT JOIN dbo.AspNetUsers actionParty
        ON 'PETRONAS\' + ai.ActionParty = actionParty.UserName
    LEFT JOIN dbo.AspNetUsers actionVerifier
        ON 'PETRONAS\' + ai.ActionVerifier = actionVerifier.UserName
    LEFT JOIN dbo.AspNetUsers reassigneActionParty
        ON 'PETRONAS\' + ai.ReassignedActionParty = reassigneActionParty.UserName
    LEFT JOIN dbo.AspNetUsers approver
        ON 'PETRONAS\' + ai.ReassignmentApprover = approver.UserName
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.[User] insertedBy
        ON insertedBy.Id = ai.InsertedBy
    LEFT JOIN #TempUser u
        ON u.Email = insertedBy.Emails
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.[User] updatedBy
        ON updatedBy.Id = ai.UpdatedBy
    LEFT JOIN #TempUser u2
        ON u2.Email = updatedBy.Emails
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.[User] subbmitedBy
        ON subbmitedBy.Id = ai.SubmittedBy
    LEFT JOIN #TempUser u3
        ON u3.Email = subbmitedBy.Emails
WHERE ai.Id NOT IN
      (
          SELECT Id FROM dbo.ActionItem
      );


--SELECT * 
--SELECT * FROM dbo.ActionItem

--SELECT * FROM dbo.EnumerationItem

SELECT * FROM IP_Products_HSEOnline_UAUC_Production.dbo.ActionItem ai