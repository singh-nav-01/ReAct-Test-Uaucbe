DELETE dbo.UAUCReport;

UPDATE dbo.AspNetUsers
SET Email = 'enterpriseAdmin@petronas.com.my'
WHERE Id = '00000000-0000-0000-0000-000000000000';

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
       u.Id,
       r.InsertedAt,
       u2.Id,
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
FROM IP_Products_HSEOnline_UAUC_Production_20190618.dbo.UAUCReport r
    --JOIN IP_Products_HSEOnline_Backoffice_Production.dbo.Tenant t
    --    ON r.TenantId = t.Id
    JOIN dbo.MDEnterprise e
        ON r.TenantId = e.UhseTenantId
    JOIN IP_Products_HSEOnline_Profile_Production_Recognition.dbo.[User] insertedBy
        ON r.InsertedBy = insertedBy.Id
    JOIN dbo.AspNetUsers u
        ON insertedBy.Emails = u.Email
           AND e.UhseTenantId = insertedBy.TenantId
    JOIN IP_Products_HSEOnline_Profile_Production_Recognition.dbo.[User] updatedBy
        ON r.UpdatedBy = updatedBy.Id
    JOIN dbo.AspNetUsers u2
        ON updatedBy.Emails = u2.Email
           AND e.UhseTenantId = updatedBy.TenantId
    LEFT JOIN dbo.AspNetUsers u3
        ON 'PETRONAS\' + r.EndorserUserName = u3.UserName COLLATE Latin1_General_CS_AS;


