
BEGIN TRAN;
DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @CredentialId UNIQUEIDENTIFIER;

SELECT 
@CredentialId = 
Id
FROM dbo.CredentialSource
WHERE DomainName LIKE '%PETRONAS%';

UPDATE dbo.MDEnterprise
SET UhseTenantId = '715DC62C-B307-4D45-9D8E-A2297DF5F5D8'
WHERE Name LIKE '%PETCO%';

--SELECT * FROM dbo.CredentialSource WHERE DomainName LIKE '%PETRONAS%'

PRINT ('Insert User');

SELECT @CredentialId = Id
FROM dbo.CredentialSource
WHERE DomainName LIKE '%PETRONAS%';

--SELECT * FROM dbo.CredentialSource WHERE DomainName LIKE '%PETRONAS%'

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

INSERT INTO dbo.AspNetUsers
(
    Id,
    FirstName,
    LastName,
    DisplayName,
    LastLoginDate,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    Email,
    EmailConfirmed,
    PhoneNumber,
    PhoneNumberConfirmed,
    TwoFactorEnabled,
    LockoutEnabled,
    AccessFailedCount,
    UserName,
    Pin,
    SuperiorLevel1,
    CredentialSourceId
)
SELECT m1.Id,                            --UserId
       m1.FirstName,                     --FirstName
       m1.LastName,                      --LastName
       m1.FirstName + ' ' + m1.LastName, --DisplayName
       m1.LastLoginDate,                 --LastLoginDate
       (
           SELECT CAST(CASE WHEN m1.IsDeleted = 1 THEN 0 ELSE 1 END AS BIT)
       ),                                --IsActive
       m1.IsDeleted,                     -- IsDeleted
       @AdminId,                         --InsertedBy
       m1.InsertedAt,                    -- InsertedAt,
       @AdminId,                         -- UpdatedBy
       m1.UpdatedAt,                     --UpdatedAt
       m1.Emails,                        --Emails
       0,                                -- EmailConfirmed
       m1.ContactNumber,                 -- PhoneNumber
       0,                                -- PhoneNumberConfirmed
       0,                                --TowFactorEnabled
       0,                                --LockoutEnabled
       0,                                --AccessFailedCount
       CASE
           WHEN m1.CredentialSource = 'Database' THEN
       (RIGHT(m1.UserName, LEN(m1.UserName) - CHARINDEX('\', m1.UserName)))
           ELSE
       ('PETRONAS\' + RIGHT(m1.UserName, LEN(m1.UserName) - CHARINDEX('\', m1.UserName)))
       END,
                                         --RIGHT(m1.UserName, LEN(m1.UserName) - CHARINDEX('\', m1.UserName)), --UserName
       NULL,                             --Pin
       NULL,                             --SuperiorLevel1
       @CredentialId
FROM IP_Products_UAUC_Profile_PETCO.dbo.[User] m1
WHERE m1.TenantId = '715DC62C-B307-4D45-9D8E-A2297DF5F5D8'
      AND NOT EXISTS
(
    SELECT 1 FROM dbo.AspNetUsers WHERE m1.Emails = Email
);


PRINT ('Insert User Role');

/***** Step 1. Create temp table *****/
INSERT INTO dbo.AspNetUserRoles
(
    UserId,
    RoleId
)
SELECT uaucUser.Id,
       uaucRole.Id
FROM IP_Products_UAUC_Profile_PETCO.dbo.[User] userHse
    JOIN IP_Products_UAUC_Profile_PETCO.dbo.UserInRoles uir
        ON userHse.Id = uir.UserId
    JOIN IP_Products_UAUC_Profile_PETCO.dbo.Role r
        ON r.Id = uir.RoleId
    JOIN dbo.AspNetRoles uaucRole
        ON uaucRole.Name = RIGHT(r.Description, LEN(r.Description) - CHARINDEX('\', r.Description))COLLATE SQL_Latin1_General_CP1_CI_AS
    JOIN dbo.AspNetUsers uaucUser
        ON uaucUser.Email = userHse.Emails COLLATE SQL_Latin1_General_CP1_CI_AS
WHERE uaucUser.Id NOT IN
      (
          SELECT UserId FROM dbo.AspNetUserRoles
      )
	   OR
	  ( 
	  uaucUser.Id  IN
      (
          SELECT UserId FROM dbo.AspNetUserRoles
      )
	  AND uaucRole.Id NOT IN 
	  (
	   SELECT RoleId FROM dbo.AspNetUserRoles where UserId = uaucUser.Id
	  )

	  )
GROUP BY uaucUser.Id,
         uaucRole.Id;

DECLARE @PetcoTenantId UNIQUEIDENTIFIER;
SELECT @PetcoTenantId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';

INSERT INTO dbo.MDEnterpriseUserMapping
(
    Id,
    UserId,
    MDEnterpriseId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       uaucUser.Id,
       @PetcoTenantId,
       1,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_UAUC_Profile_PETCO.dbo.[User] u
    JOIN dbo.AspNetUsers uaucUser
        ON u.Emails = uaucUser.Email COLLATE Latin1_General_CI_AI;

DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';

UPDATE dbo.MDLocation
SET LocationTypeId = '4A7905B0-9ACA-4FBD-A098-D1D1C10EF924'
WHERE LocationTypeId = 'E2E8FD26-F388-49F1-9077-A0398C21C02B';

DELETE dbo.MDLocationType
WHERE Id = 'E2E8FD26-F388-49F1-9077-A0398C21C02B';

PRINT ('Insert Location Type');

INSERT INTO dbo.MDLocationType
(
    Id,
    Name,
    Description,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    MDEnterpriseId
)
SELECT NEWID(),
       lt.Name,
       lt.Description,
       lt.IsActive,
       lt.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       @MdEnterPriseId
FROM IP_Products_UAUC_Common_PETCO.dbo.LocationType lt
    LEFT JOIN IP_Products_UAUC_Common_PETCO.dbo.LocationType lt2
        ON (
               lt.Name = lt2.Name COLLATE Latin1_General_CI_AI
               AND lt.Id < lt2.Id
           )
WHERE lt2.Id IS NULL
      AND lt.Name COLLATE Latin1_General_CI_AI NOT IN
          (
              SELECT Name FROM dbo.MDLocationType
          );

PRINT ('Insert Location');

INSERT INTO dbo.MDLocation
(
    Id,
    Name,
    AcronymName,
    Description,
    [Order],
    IsOnShore,
    IsPerformanceReportRequired,
    IntegratedLocationId,
    LocationParentId,
    MDEnterpriseId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    LocationTypeId
)
SELECT l.Id,
       l.Name,
       '',
       l.Description,
       0,
       l.IsOnShore,
       0,
       NULL,
       l.ParentLocationId,
       e.Id,
       l.IsActive,
       l.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       uaucLt.Id
FROM IP_Products_UAUC_Common_PETCO.dbo.Location l
    JOIN IP_Products_UAUC_Common_PETCO.dbo.LocationType lt
        ON l.LocationTypeId = lt.Id
    JOIN dbo.MDLocationType uaucLt
        ON lt.Name = uaucLt.Name COLLATE SQL_Latin1_General_CP1_CI_AS
    JOIN dbo.MDEnterprise e
        ON l.TenantId = e.UhseTenantId
WHERE uaucLt.Id != 'E2E8FD26-F388-49F1-9077-A0398C21C02B'
      AND l.Id NOT IN
          (
              SELECT Id FROM dbo.MDLocation
          );
DECLARE @RoleId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @PetcoTenantId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';


SELECT @RoleId = Id
FROM dbo.AspNetRoles
WHERE Name LIKE '%Endorser%';

--DELETE MDRoleGroupProperty;

--INSERT INTO dbo.MDRoleGroupProperty
--(
--    Id,
--    Name,
--    Description,
--    RoleId,
--    MDEnterpriseId,
--    MDLocationId,
--    IsActive,
--    IsDeleted,
--    InsertedById,
--    InsertedAt,
--    UpdatedById,
--    UpdatedAt
--)
--SELECT NEWID(),
--       l.Name + '_UAUC Endorser',
--       NULL,
--       @RoleId,
--       e.Id,
--       lu.LocationId,
--       1,
--       lu.IsDeleted,
--       @AdminId,
--       GETDATE(),
--       @AdminId,
--       GETDATE()
--FROM IP_Products_HSEOnline_Common_Production.dbo.LocationUser lu
--    JOIN IP_Products_HSEOnline_Common_Production.dbo.Location l
--        ON l.Id = lu.LocationId
--    JOIN dbo.MDEnterprise e
--        ON lu.TenantId = e.UhseTenantId
--WHERE lu.Type = 'UAUC_Observation_Endorser'
--      AND lu.Id IN
--          (
--              SELECT MAX(Id)
--              FROM IP_Products_HSEOnline_Common_Production.dbo.LocationUser WHERE l.IsDeleted = 0 AND l.IsActive = 1
--              GROUP BY LocationId
--          )
--ORDER BY l.Name;
PRINT ('Insert Role Group Property for Endorser');
INSERT INTO dbo.MDRoleGroupProperty
(
    Id,
    Name,
    Description,
    RoleId,
    MDEnterpriseId,
    MDLocationId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       l.Name + ' Endorser',
       l.Name + ' Endorser',
       @RoleId,
       l.MDEnterpriseId,
       l.Id,
       1,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM dbo.MDLocation l
WHERE l.MDEnterpriseId = @PetcoTenantId;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';


SELECT @RoleId = Id
FROM dbo.AspNetRoles
WHERE Name LIKE '%Endorser%';

PRINT ('Insert Role Group Property User Mapping');
INSERT INTO dbo.RoleGroupPropertyUserMapping
(
    Id,
    UserId,
    RoleGroupPropertyId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       uaucUser.Id,
       r.Id,
       1,
       lu.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_UAUC_Common_PETCO.dbo.LocationUser lu
     JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] u
        ON lu.UserId = u.Id
    JOIN dbo.AspNetUsers uaucUser
        ON u.Emails = uaucUser.Email COLLATE Latin1_General_CI_AI
    JOIN dbo.MDRoleGroupProperty r
        ON lu.LocationId = r.MDLocationId
           AND r.RoleId = @RoleId
WHERE lu.Type = 'UAUC_Observation_Endorser';

DECLARE @GroupId UNIQUEIDENTIFIER;

SELECT @GroupId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

--PRINT @GroupId;
--DELETE dbo.MDCheckListEnterpriseMapping
--DELETE dbo.MDChecklist

PRINT ('Insert Parent Checklist');

--INSERT parent checklist

INSERT INTO dbo.MDChecklist
(
    Id,
    Name,
    Description,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    Type,
    ParentId,
    MDEnterpriseId
)
SELECT u.Id,
       u.Name,
       u.Description,
       u.IsActive,
       0,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       u.Type,
       NULL,
       @GroupId
FROM IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist u
   
WHERE u.ParentId IS NULL
	  AND u.IsDeleted = 0

PRINT ('Insert Child Checklist');

INSERT INTO dbo.MDChecklist
(
    Id,
    Name,
    Description,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    Type,
    ParentId,
    MDEnterpriseId
)
SELECT u.Id,
       u.Name,
       u.Description,
       u.IsActive,
       0,
	   @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       u.Type,
       u.ParentId,
       @GroupId
FROM IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist u

WHERE u.ParentId IS NOT NULL
	  AND u.IsDeleted = 0

PRINT ('Insert Update Checklist by Enterprise');

SELECT UhseTenantId
INTO #TenantIds
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';
--WHERE TenantStatus = 'Active';
DECLARE @TenantId UNIQUEIDENTIFIER;

WHILE EXISTS (SELECT * FROM #TenantIds)
BEGIN
    SELECT TOP 1
           @TenantId = UhseTenantId
    FROM #TenantIds
    ORDER BY UhseTenantId ASC;

    SELECT @MdEnterPriseId = Id
    FROM dbo.MDEnterprise
    WHERE UhseTenantId = @TenantId;

    INSERT INTO dbo.MDCheckListEnterpriseMapping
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
           @MdEnterPriseId,
           c.Id,
           1,
           0,
           c.InsertedById,
           GETDATE(),
           c.UpdatedById,
           GETDATE(),
           'Inactive'
    FROM dbo.MDChecklist c
    WHERE c.Id NOT IN
          (
              SELECT C.Id
              FROM dbo.MDChecklist C
                  JOIN IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist UC
                      ON C.Name = UC.Name COLLATE Latin1_General_CI_AI
                         AND C.Type = UC.Type COLLATE Latin1_General_CI_AI
              WHERE UC.TenantId = @TenantId
                    AND UC.IsActive = 1
          );

    PRINT (@TenantId);
    DELETE #TenantIds
    WHERE UhseTenantId = @TenantId;
END;
DROP TABLE #TenantIds;
GO

DECLARE @AdminId UNIQUEIDENTIFIER;
DECLARE @MdEnterPriseId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';
PRINT ('Insert Finding Category');
INSERT INTO dbo.MDFindingCategory
(
    Id,
    Name,
    Description,
    IsActive,
    RequireLeastOneActionItem,
    ForOtherModules,
    Sequence,
    ForUAUC,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    MDEnterpriseId
)
SELECT NEWID(),
       f.Name,
       f.Description,
       f.IsActive,
       f.RequireLeastOneActionItem,
       f.ForOtherModules,
       f.Sequence,
       f.ForUAUC,
       f.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       @MdEnterPriseId
FROM IP_Products_UAUC_Common_PETCO.dbo.FindingCategory f
    JOIN
    (
        SELECT MAX(UpdatedAt) [MaxUpdated],
               Name
        FROM IP_Products_UAUC_Common_PETCO.dbo.FindingCategory
        GROUP BY Name
    ) findingGroup
        ON f.Name = findingGroup.Name COLLATE Latin1_General_CI_AI
           AND f.UpdatedAt = findingGroup.MaxUpdated
WHERE f.Name COLLATE Latin1_General_CI_AI NOT IN
      (
          SELECT Name FROM dbo.MDFindingCategory
      );

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @MdEnterPriseId = Id
FROM dbo.MDEnterprise
WHERE Name LIKE '%Petronas%';

PRINT ('Insert Priority');

INSERT INTO dbo.Priority
(
    Id,
    Name,
    Description,
    Status,
    iHSE,
    iHSEValue,
    iHSEName,
    Duration,
    DurationCategory,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    MDEnterpriseId
)
SELECT NEWID(),
       p.Name,
       p.Description,
       p.Status,
       p.iHSE,
       p.iHSEValue,
       p.iHSEName,
       p.Duration,
       p.DurationCategory,
       1,
       p.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE(),
       @MdEnterPriseId
FROM IP_Products_UAUC_Common_PETCO.dbo.Priority p
    JOIN
    (
        SELECT MAX(UpdatedAt) [MaxUpdated],
               Name
        FROM IP_Products_UAUC_Common_PETCO.dbo.Priority
        GROUP BY Name
    ) priorityGroup
        ON p.Name = priorityGroup.Name COLLATE Latin1_General_CI_AI
           AND p.UpdatedAt = priorityGroup.MaxUpdated
WHERE p.Name COLLATE Latin1_General_CI_AI NOT IN
      (
          SELECT Name FROM dbo.Priority
      );

PRINT ('Insert UAUC Report');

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


INSERT INTO dbo.UAUCReport
(
    Id,
    RunningNumber,
    ReportNo,
    IsSubmitOwnReport,
    TypeOfSubmission,
    Reporter,
    Department,
    ObservationDateTime,
    LocationId,
    ExactLocation,
    Observation,
    HazardDescription,
    CorrectionImmediateAction,
    CorrectionImmediateActionStatusId,
    IsUnsafeAct,
    IsUnsafeCondition,
    IsNearMiss,
    IsProcessSafety,
    HazardClassification,
    EndorserUserName,
    Checklist,
    OtherChecklists,
    Activity,
    HasSubmittedAllFindings,
    WorkflowInstanceId,
    IsRelatedToIncident,
    IsRelatedToZeto,
    StopWork,
    EndorsedDate,
    SubmittedDate,
    IsSafeAct,
    IsRegisteredUser,
    ActionTaken,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    CompanyId,
    SponsoringDepartmentId,
    IsExternalReporter,
    ReporterId,
    EndorserUserId,
    MDEnterpriseId,
    MDSWACategoryId,
    IsSyncFromUhse,
    Status
)
SELECT r.Id,
       r.RunningNumber,
       r.ReportNo,
       r.IsSubmitOwnReport,
       r.TypeOfSubmission,
       r.Reporter,
       r.Department,
       r.ObservationDateTime,
       r.LocationId,
       r.ExactLocation,
       r.Observation,
       r.HazardDescription,
       r.CorrectionImmediateAction,
       r.CorrectionImmediateActionStatusId,
       r.IsUnsafeAct,
       r.IsUnsafeCondition,
       r.IsNearMiss,
       r.IsProcessSafety,
       r.HazardClassification,
       r.EndorserUserName,
       r.Checklist,
       r.OtherChecklists,
       r.Activity,
       r.HasSubmittedAllFindings,
       r.WorkflowInstanceId,
       r.IsRelatedToIncident,
       r.IsRelatedToZeto,
       r.StopWork,
       r.EndorsedDate,
       r.SubmittedDate,
       r.IsSafeAct,
       r.IsRegisteredUser,
       r.ActionTaken,
       r.IsDeleted,
       CASE
           WHEN u.Id IS NULL THEN
               '00000000-0000-0000-0000-000000000000'
           ELSE
               u.Id
       END,
       r.InsertedAt,
       CASE
           WHEN u2.Id IS NULL THEN
               '00000000-0000-0000-0000-000000000000'
           ELSE
               u2.Id
       END,
       r.UpdatedAt,
       r.CompanyId,
       r.SponsoringDepartmentId,
       r.IsExternalReporter,
       NULL,
       u3.Id,
       e.Id,
       NULL,
       1,
       r.Status
FROM IP_Products_UAUC_Main_PETCO.dbo.UAUCReport r
    --JOIN IP_Products_HSEOnline_Backoffice_Production.dbo.Tenant t
    --    ON r.TenantId = t.Id
    JOIN dbo.MDEnterprise e
        ON r.TenantId = e.UhseTenantId
    JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] insertedBy
        ON insertedBy.Id = r.InsertedBy
    LEFT JOIN #TempUser u
        ON u.Email = insertedBy.Emails  COLLATE SQL_Latin1_General_CP1_CI_AS
    JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] updatedBy
        ON updatedBy.Id = r.UpdatedBy
    LEFT JOIN #TempUser u2
        ON u2.Email = updatedBy.Emails COLLATE SQL_Latin1_General_CP1_CI_AS
    --AND u2.LastLoginDate IS NOT NULL
    LEFT JOIN dbo.AspNetUsers u3
        ON 'PETRONAS\' + r.EndorserUserName = u3.UserName COLLATE Latin1_General_CS_AS
--AND u3.LastLoginDate IS NOT NULL
--WHERE r.Id NOT IN (SELECT e.Id FROM dbo.UAUCReport)

PRINT('Original Report count')
SELECT COUNT(*) FROM IP_Products_UAUC_Main_PETCO.dbo.UAUCReport

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

PRINT ('Insert UAUC Report Checklist');

INSERT INTO dbo.UAUCReportChecklist
(
    Id,
    UAUCReportId,
    ChecklistId,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       r.UAUCReportId,
       c.Id,
       r.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_UAUC_Main_PETCO.dbo.UAUCReportChecklist r
    JOIN IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist l
        ON r.ChecklistId = l.Id
    JOIN dbo.MDChecklist c
        ON l.Name = c.Name COLLATE Latin1_General_CI_AS
WHERE r.UAUCReportId NOT IN
      (
          SELECT UAUCReportId FROM dbo.UAUCReportChecklist
      )
      AND r.UAUCReportId IN
          (
              SELECT Id FROM dbo.UAUCReport
          );

PRINT ('Insert Finding');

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
       @AdminId,
       f.InsertedAt,
       @AdminId,
       f.UpdatedAt,
       e.Id,
       f.Status
FROM IP_Products_UAUC_Main_PETCO.dbo.Finding f
    JOIN dbo.MDEnterprise e
        ON e.UhseTenantId = f.TenantId
    JOIN IP_Products_UAUC_Common_PETCO.dbo.FindingCategory fc
        ON fc.Id = f.FindingCategoryId
    JOIN dbo.MDFindingCategory uaucFc
        ON uaucFc.Name = fc.Name COLLATE Latin1_General_CI_AS
WHERE f.Id NOT IN
      (
          SELECT Id FROM dbo.Finding
      )
      AND f.UAUCReportId IN
          (
              SELECT Id FROM dbo.UAUCReport
          );


PRINT ('Insert Action Item');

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
       ai.SubmittedBy,
       ai.SubmittedDate,
       ai.HasApprovedRevisedDueDate,
       NULL,
       ai.WorkflowInstanceId,
       ai.IsVerified,
       ai.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       ai.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       ai.UpdatedAt,
       actionParty.Id,
       reassigneActionParty.Id,
       actionVerifier.Id,
       e.Id,
       approver.Id,
       ai.Status
FROM IP_Products_UAUC_Main_PETCO.dbo.ActionItem ai
    LEFT JOIN IP_Products_UAUC_Common_PETCO.dbo.EnumerationItem actionType
        ON ai.ActionTypeId = actionType.Id
    JOIN dbo.EnumerationItem uaucEi
        ON actionType.Name = uaucEi.Name COLLATE Latin1_General_CI_AI
    LEFT JOIN IP_Products_UAUC_Common_PETCO.dbo.Priority hseP
        ON hseP.Id = ai.PriorityId
    JOIN dbo.Priority p
        ON hseP.Name = p.Name COLLATE Latin1_General_CI_AI
    LEFT JOIN IP_Products_UAUC_Common_PETCO.dbo.EnumerationItem completionStatus
        ON completionStatus.Id = ai.CompletionStatusId
    JOIN dbo.EnumerationItem uaucEi2
        ON uaucEi2.Name = completionStatus.Name COLLATE Latin1_General_CI_AI
    LEFT JOIN dbo.AspNetUsers actionParty
        ON 'PETRONAS\' + ai.ActionParty = actionParty.UserName COLLATE Latin1_General_CI_AI
    LEFT JOIN dbo.AspNetUsers actionVerifier
        ON 'PETRONAS\' + ai.ActionVerifier = actionVerifier.UserName COLLATE Latin1_General_CI_AI
    LEFT JOIN dbo.AspNetUsers reassigneActionParty
        ON 'PETRONAS\' + ai.ReassignedActionParty = reassigneActionParty.UserName COLLATE Latin1_General_CI_AI
    LEFT JOIN dbo.AspNetUsers approver
        ON 'PETRONAS\' + ai.ReassignmentApprover = approver.UserName COLLATE Latin1_General_CI_AI
    JOIN dbo.MDEnterprise e
        ON ai.TenantId = e.UhseTenantId
WHERE ai.Id NOT IN
      (
          SELECT Id FROM dbo.ActionItem
      );

PRINT ('Insert ActionItemOtherActionParty');

INSERT INTO dbo.ActionItemOtherActionParty
(
    Id,
    ActionItemId,
    UserName,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    UserId
)
SELECT ap.Id,
       ap.ActionItemId,
       u.UserName,
       ap.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       ap.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       ap.UpdatedAt,
       u.Id
FROM IP_Products_UAUC_Main_PETCO.dbo.ActionItemOtherActionParty ap
    JOIN dbo.AspNetUsers u
        ON 'PETRONAS\' + ap.UserName = u.UserName COLLATE Latin1_General_CI_AI;

PRINT ('Insert ActionVerifiers');

INSERT INTO dbo.ActionVerifiers
(
    Id,
    ActionItemId,
    UserName,
    IsVerified,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    UserId
)
SELECT ap.Id,
       ap.ActionItemId,
       u.UserName,
       ap.IsVerified,
       ap.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       ap.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       ap.UpdatedAt,
       u.Id
FROM IP_Products_UAUC_Main_PETCO.dbo.ActionVerifiers ap
    JOIN dbo.AspNetUsers u
        ON 'PETRONAS\' + ap.UserName = u.UserName  COLLATE Latin1_General_CI_AI;

PRINT ('Insert ActionItemRecommendedLocation');

INSERT INTO dbo.ActionItemRecommendedLocation
(
    Id,
    ActionItemId,
    LocationId,
    IsORCF,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT l.Id,
       l.ActionItemId,
       l.LocationId,
       l.IsORCF,
       l.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       l.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       l.UpdatedAt
FROM IP_Products_UAUC_Main_PETCO.dbo.ActionItemRecommendedLocation l
WHERE l.ActionItemId IN
      (
          SELECT Id FROM dbo.ActionItem
      )
      AND l.Id NOT IN
          (
              SELECT Id FROM ActionItemRecommendedLocation
          );

--SELECT * FROM dbo.AspNetUsers



DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT @WorkflowConfigurationId = Id
FROM dbo.WorkflowConfiguration
WHERE Name LIKE '%UAUC Report%';

--SELECT * FROM dbo.WorkflowState WHERE WorkflowConfigurationId = 'A19E385F-A3F6-4BCF-824B-B0383723F383'

PRINT ('Insert UAUC WorkflowInstance');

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
      AND r.WorkflowInstanceId NOT IN
          (
              SELECT Id FROM dbo.WorkflowInstance
          );


SELECT @WorkflowConfigurationId = Id
FROM dbo.WorkflowConfiguration
WHERE Name LIKE '%Finding%';

PRINT ('Insert Finding WorkflowInstance');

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
FROM dbo.Finding r
    JOIN dbo.WorkflowState ws
        ON r.Status = ws.InternalName
WHERE ws.WorkflowConfigurationId = @WorkflowConfigurationId
      AND r.WorkflowInstanceId != '00000000-0000-0000-0000-000000000000'
      AND r.WorkflowInstanceId NOT IN
          (
              SELECT Id FROM dbo.WorkflowInstance
          );


SELECT @WorkflowConfigurationId = Id
FROM dbo.WorkflowConfiguration
WHERE Name LIKE '%ActionItem%';

PRINT ('Insert Action Item WorkflowInstance');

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
FROM dbo.ActionItem r
    JOIN dbo.WorkflowState ws
        ON r.Status = ws.InternalName
WHERE ws.WorkflowConfigurationId = @WorkflowConfigurationId
      AND r.WorkflowInstanceId != '00000000-0000-0000-0000-000000000000'
      AND r.WorkflowInstanceId NOT IN
          (
              SELECT Id FROM dbo.WorkflowInstance
          );


--DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

PRINT ('Insert Task View');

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
       NULL,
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
WHERE wit.Id NOT IN
      (
          SELECT Id FROM dbo.WorkflowTaskView
      );

--DECLARE @WorkflowConfigurationId UNIQUEIDENTIFIER;
SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

PRINT ('Insert WorkflowTaskViewAuthorize');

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
FROM IP_Products_UAUC_Common_PETCO.dbo.WorkflowInstanceTaskAuthorizeUser tu
WHERE tu.Id NOT IN
      (
          SELECT Id FROM dbo.WorkflowTaskViewAuthorize
      )
      AND tu.UserId IN
          (
              SELECT Id FROM dbo.AspNetUsers
          )
      AND tu.WorkflowInstanceTaskId IN
          (
              SELECT Id FROM dbo.WorkflowTaskView
          );


DROP table #Thien_UserRoleProperty
PRINT ('Insert Role Group Property');
--### Prepare data
SELECT '00000000-0000-0000-0000-000000000000' AS UaucUserId,
       u.Emails,
       r.Name AS HseRoleName,
       r.DisplayName AS HseRoleDisplayName,
       (RIGHT(r.Name, LEN(r.Name) - CHARINDEX('_', r.Name))) AS HseRoleRoleNameWithoutTenant,
       '            ' AS TenantName,
       '00000000-0000-0000-0000-000000000000' AS UaucRoleId,
       '00000000-0000-0000-0000-000000000000' AS UaucMdEnterpriseId,
       r.TenantId AS HseTenantId,
       '                                                            ' AS UaucOpuName
INTO #Thien_UserRoleProperty
FROM IP_Products_UAUC_Profile_PETCO.dbo.[User] u
    INNER JOIN IP_Products_UAUC_Profile_PETCO.dbo.UserInRoles ur
        ON ur.UserId = u.Id
    INNER JOIN IP_Products_UAUC_Profile_PETCO.dbo.Role r
        ON r.Id = ur.RoleId
WHERE u.IsDeleted = 0
      AND ur.IsDeleted = 0
      AND r.IsDeleted = 0
      AND r.DisplayName COLLATE Latin1_General_CI_AI IN
          (
              SELECT Name FROM dbo.AspNetRoles
          );


--### Update lacking columns
UPDATE urp
SET urp.TenantName = t.Name
FROM #Thien_UserRoleProperty urp
    INNER JOIN IP_Products_UAUC_Backoffice_PETCO.dbo.Tenant t
        ON t.Id = urp.HseTenantId;


UPDATE urp
SET urp.UaucRoleId = r.Id
FROM #Thien_UserRoleProperty urp
    INNER JOIN dbo.AspNetRoles r
        ON r.Name COLLATE Latin1_General_CI_AI = urp.HseRoleDisplayName;


UPDATE urp
SET urp.UaucMdEnterpriseId = e.Id,
    urp.UaucOpuName = e.Name
FROM #Thien_UserRoleProperty urp
    INNER JOIN dbo.MDEnterprise e
        ON e.UhseTenantId = urp.HseTenantId;

UPDATE urp
SET urp.UaucUserId = u.Id
FROM #Thien_UserRoleProperty urp
    INNER JOIN dbo.AspNetUsers u
        ON u.Email COLLATE Latin1_General_CI_AI = urp.Emails;


--### Insert into MDRoleGroupProperty
INSERT INTO dbo.MDRoleGroupProperty
(
    Id,
    Name,
    Description,
    RoleId,
    MDEnterpriseId,
    MDLocationId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),                                                      -- Id - uniqueidentifier
       TenantName + '_' + HseRoleDisplayName AS Name,                -- Name - nvarchar(max)
       'Group Properties of ' + HseRoleDisplayName AS [Description], -- Description - nvarchar(max)
       UaucRoleId,                                                   -- RoleId - uniqueidentifier
       UaucMdEnterpriseId,                                           -- MDEnterpriseId - uniqueidentifier
       NULL,                                                         -- MDLocationId - uniqueidentifier
       1,                                                            -- IsActive - bit
       0,                                                            -- IsDeleted - bit
       '00000000-0000-0000-0000-000000000000',                       -- InsertedById - uniqueidentifier
       GETDATE(),                                                    -- InsertedAt - datetime
       '00000000-0000-0000-0000-000000000000',                       -- UpdatedById - uniqueidentifier
       GETDATE()                                                     -- UpdatedAt - datetime
FROM
(
    SELECT DISTINCT
           HseRoleDisplayName,
           UaucRoleId,
           UaucMdEnterpriseId,
           TenantName
    FROM #Thien_UserRoleProperty
) t
    LEFT JOIN dbo.MDRoleGroupProperty t2
        ON t.UaucRoleId = t2.RoleId
           AND t.UaucMdEnterpriseId = t2.MDEnterpriseId
           AND t2.MDLocationId IS NULL
WHERE t2.Id IS NULL
      AND t.UaucMdEnterpriseId <> '00000000-0000-0000-0000-000000000000';





--### Insert into RoleGroupPropertyUserMapping
INSERT INTO dbo.RoleGroupPropertyUserMapping
(
    Id,
    UserId,
    RoleGroupPropertyId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),                                -- Id - uniqueidentifier
       t.UaucUserId,                           -- UserId - uniqueidentifier
       t2.Id,                                  -- RoleGroupPropertyId - uniqueidentifier
       1,                                      -- IsActive - bit
       0,                                      -- IsDeleted - bit
       '00000000-0000-0000-0000-000000000000', -- InsertedById - uniqueidentifier
       GETDATE(),                              -- InsertedAt - datetime
       '00000000-0000-0000-0000-000000000000', -- UpdatedById - uniqueidentifier
       GETDATE()                               -- UpdatedAt - datetime
FROM #Thien_UserRoleProperty t
    INNER JOIN dbo.MDRoleGroupProperty t2
        ON t.UaucMdEnterpriseId = t2.MDEnterpriseId
           AND t.UaucRoleId = t2.RoleId
           AND t2.MDLocationId IS NULL
    LEFT JOIN dbo.RoleGroupPropertyUserMapping t3
        ON t.UaucUserId = t3.UserId
           AND t2.Id = t3.RoleGroupPropertyId
WHERE t3.Id IS NULL
      AND t.UaucUserId <> '00000000-0000-0000-0000-000000000000';

COMMIT;

SELECT *
FROM dbo.MDEnterprise
WHERE Name LIKE '%PETCO%';
--		  BACKUP DATABASE UAUC_Prod_20190716 
--TO DISK = 'E:\Db Backup\UAUC\UAUC_Prod_20190716.BAK' WITH INIT
--GO
