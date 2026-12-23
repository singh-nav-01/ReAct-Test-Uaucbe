using Petronas.Domain.ViewModel.Common;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class UaucReportViewModel : BaseWorkflowViewModel
    {
        public int RunningNumber { get; set; }
        public string ReportNo { get; set; }

        public bool IsSubmitOwnReport { get; set; }

        public string TypeOfSubmission { get; set; }

        public string Reporter { get; set; }
        public Guid? ReporterId { get; set; }

        public string ReporterUserName { get; set; }

        public string EmailReporter { get; set; }

        public string Department { get; set; }

        public DateTime? ObservationDateTime { get; set; }

        public string ObservationOnlyTime { get; set; }
        public Guid? LocationId { get; set; }
        public bool? IsActiveLocation { get; set; }
        public List<Guid> LocationIds { get; set; }
        public List<Guid> LocationPdtIds { get; set; }
        public List<Guid> LocationImIds { get; set; }

        public string ExactLocation { get; set; }

        public string Observation { get; set; }

        public string uaucReference { get; set; }

        public string HazardDescription { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public Guid CorrectionImmediateActionStatusId { get; set; }

        public bool IsUnsafeAct { get; set; }

        public bool IsUnsafeCondition { get; set; }

        public bool IsWFH { get; set; }

        public bool IsNearMiss { get; set; }

        public bool IsProcessSafety { get; set; }

        public string HazardClassification { get; set; }

        public string EndorserDisplayName { get; set; }
        public string EndorserUserName { get; set; }
        public string EndorserEmail { get; set; }
        public Guid? EndorserUserId { get; set; }


        public Guid? ResumptionAuthorityId { get; set; }


        public IEnumerable<string> Checklist { get; set; }

        public string OtherChecklists { get; set; }

        public string Activity { get; set; }

        public bool HasSubmittedAllFindings { get; set; }

        public Guid? WorkflowInstanceId { get; set; }

        public bool? IsRelatedToIncident { get; set; }

        public bool? IsRelatedToZeto { get; set; }

        public bool? StopWork { get; set; }

        public bool? PtwRelated { get; set; }
        public string PtwNumber { get; set; }

        public DateTime? EndorsedDate { get; set; }

        public DateTime? ResumptionAuthorityDate { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public bool IsSafeAct { get; set; }

        public bool IsRegisteredUser { get; set; }

        public string ActionTaken { get; set; }

        public string Status { get; set; }

        public bool CanDelete { get; set; }

        public string ReassignReporter { get; set; }

        public string LocationName { get; set; }

        public string StopWorkValue { get; set; }

        public List<string> HazardClassifications { get; set; }

        public Guid? SponsoringDepartmentId { get; set; }

        //public string SponsoringDepartment { get; set; }
        public string CompanyOid { get; set; }


        public Guid InsertedById { get; set; }

        public string Remark { get; set; }

        public Guid MDEnterpriseId { get; set; }

        public bool? IsEndorsed { get; set; }

        public bool? IsClosed { get; set; }


        public string ActionBy { get; set; }
        public DateTime? ActionDate { get; set; }

        public Guid? MdSWACategoryId { get; set; }

        public bool? IsSyncFromUhse { get; set; }

        public bool? IsFromMobile { get; set; }

        public Guid? LevelId { get; set; }

        public Guid? OrganizationId { get; set; }

        public bool? IsHse { get; set; }

        public Guid? TenantCareUserId { get; set; }

        public bool? IsOfflineMode { get; set; }

        public int? NumberOfPeopleObserved { get; set; }

        public string ActivityPerformedBy { get; set; }

        public List<KeyValueViewModel> OtherEndorser { get; set; }

        public List<UaucOtherObserver> OtherObserver { get; set; }

        public bool HasOtherObserver
        {
            get { return OtherObserver != null && OtherObserver.Any(); }
        }

        public bool IsStaff { get; set; }

        public List<Guid> UAUCReportActivityIds { get; set; }

        public string RemarkOtherActivity { get; set; }

        public string CompanyActivityPerformed { get; set; }

        public bool? IsProcessArea { get; set; }

        public string OtherObserver1 { get; set; }

        public string RegisterOtherObserver1 { get; set; }

        public string EmailOtherObserver1 { get; set; }

        public string OtherObserver2 { get; set; }

        public string RegisterOtherObserver2 { get; set; }

        public string EmailOtherObserver2 { get; set; }

        public string ParentLocation { get; set; }

        public Guid? LocationPdtId { get; set; }
        public string ClosureRemark { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public bool? IsNearRepeat { get; set; }
        public bool IsAbleToClose { get; set; }
        public string AiscObservationSource { get; set; }

        public List<UaucCompulsorySetting> CompulsorySettings { get; set; }
        public List<string> ActionItemStatuses { get; set; }
        public bool? IsHighPotential { get; set; }
        public string InvestigationRootCause { get; set; }
        public string TimeUpdateInvestigationRootCause { get; set; }
        public List<InvestigationDetailModel> InvestigationDetail { get; set; }
        public RootCauseCategoryModel RootCauseCategory { get; set; }
        public Guid? TypeOfEmergencyResponseId { get; set; }
        public string AiscAttachment { get; set; }
        public Guid? LocationImId { get; set; }
        public Guid? IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public string IncidentUrl { get; set; }
        public bool? IsResolveMySelf { get; set; }
        public bool? IsGeneratedByPublicForm { get; set; }
        public Guid? EndorserResumptionDepartmentId { get; set; }
    }

    public class UaucOtherObserver
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; }
        public bool IsRegisterUser { get; set; }
        public Guid UAUCReportId { get; set; }
        public Guid? UserId { get; set; }
        public DateTime InsertedAt { get; set; }
        public string Email { get; set; }

    }

    public class UaucCompulsorySetting
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsCompulsory { get; set; }
    }

    public class InvestigationDetailModel
    {
        public Guid Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public int Order { get; set; }
        public string TimeUpdated { get; set; }
    }

    public class RootCauseCategoryModel
    {
        public string RootCause { get; set; }
        public string OthersRootCause { get; set; }

        public List<string> ListRootCause
        {
            get
            {
                return !string.IsNullOrEmpty(RootCause) ? RootCause.Split(',').ToList() : new List<string>();
            }
        }
    }
}
