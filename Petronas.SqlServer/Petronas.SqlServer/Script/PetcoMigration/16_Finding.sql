DECLARE @AdminId UNIQUEIDENTIFIER;
--DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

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


INSERT INTO dbo.Finding
(
    Id,
    RunningNumber,
    UAUCReportId,
    FindingCategoryId,
    FindingDetails,
    WorkflowInstanceId,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    MDEnterpriseId,
    Status
)
SELECT f.Id,
       f.RunningNumber,
       f.UAUCReportId,
       uaucFc.Id,
       f.FindingDetails,
       f.WorkflowInstanceId,
       f.IsDeleted,
       CASE
           WHEN u.Id IS NULL THEN
               '00000000-0000-0000-0000-000000000000'
           ELSE
               u.Id
       END,
       f.InsertedAt,
       CASE
           WHEN u2.Id IS NULL THEN
               '00000000-0000-0000-0000-000000000000'
           ELSE
               u2.Id
       END,
       f.UpdatedAt,
       e.Id,
       f.Status
FROM IP_Products_HSEOnline_UAUC_Production.dbo.Finding f
    JOIN dbo.MDEnterprise e
        ON e.UhseTenantId = f.TenantId
    JOIN IP_Products_HSEOnline_Common_Production.dbo.FindingCategory fc
        ON fc.Id = f.FindingCategoryId
    JOIN dbo.MDFindingCategory uaucFc
        ON uaucFc.Name = fc.Name COLLATE Latin1_General_CI_AS
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.[User] insertedBy
        ON insertedBy.Id = f.InsertedBy
    LEFT JOIN #TempUser u
        ON u.Email = insertedBy.Emails
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.[User] updatedBy
        ON updatedBy.Id = f.UpdatedBy
    LEFT JOIN #TempUser u2
        ON u2.Email = updatedBy.Emails
WHERE f.Id NOT IN
      (
          SELECT Id FROM dbo.Finding
      )
      AND f.UAUCReportId IN
          (
              SELECT Id FROM dbo.UAUCReport
          );



