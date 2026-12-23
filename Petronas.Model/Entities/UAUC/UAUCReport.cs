using Petronas.Core.Common;
using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities.UAUC;
using Petronas.Model.NotMapping.HistoryTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCReport")]
    public class UAUCReport : EntityBase, ISingleEnterpriseBase, IHistoryTracker, IWorkflowStatus
    {
        public virtual UAUCAnalytic Analytic { get; set; }
        public virtual UAUCAnalyticNR AnalyticNR { get; set; }
        public virtual UAUCAnalyticPreprocessing AnalyticPreprocessing { get; set; }
        public virtual UAUCAnalyticSafe AnalyticSafe { get; set; }
        public virtual UAUCAnalyticSubcategory UAUCAnalyticSubcategory { get; set; }

        public int RunningNumber { get; set; }

        [MaxLength(255)]
        [Required]
        [Logger("Reporter No.")]
        public string ReportNo { get; set; }

        public bool IsSubmitOwnReport { get; set; }

        [MaxLength(255)]
        [Logger("Type Of Submission")]
        public string TypeOfSubmission { get; set; }

        [MaxLength(255)]
        [Logger("Reporter/Observer Name")]
        public string Reporter { get; set; }

        [MaxLength(255)]
        [Logger("Company/Department")]
        public string Department { get; set; }

        [Logger("Observation Date Time", Constant.DateTimeFormat)]
        public DateTime? ObservationDateTime { get; set; }

        [Logger("Location", false)]
        [ForeignKeyLogger("MDLocation", "Name")]
        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        //[MaxLength(255)]
        [Logger("Exact Location")]
        public string ExactLocation { get; set; }

        //[MaxLength(255)]
        [Logger("Observation")]
        public string Observation { get; set; }

        [Logger("Hazard Description")]
        public string HazardDescription { get; set; }

        [Logger("Correction/Immediate Action")]
        public string CorrectionImmediateAction { get; set; }

        public Guid CorrectionImmediateActionStatusId { get; set; }

        public bool IsUnsafeAct { get; set; }

        public bool IsUnsafeCondition { get; set; }

        public bool IsNearMiss { get; set; }

        public bool IsProcessSafety { get; set; }

        [MaxLength(50)]
        public string HazardClassification { get; set; }

        [MaxLength(255)]
        [Logger("Endorser", true, null, true)]
        public string EndorserUserName { get; set; }

        [Logger(false)]
        public Guid? EndorserUserId { get; set; }
        [ForeignKey("EndorserUserId")]
        public virtual ApplicationUser EndorserUser { get; set; }

        [Logger(false)]
        public Guid? ResumptionAuthorityId { get; set; }
        [ForeignKey("ResumptionAuthorityId")]
        public virtual ApplicationUser ResumptionAuthority { get; set; }

        [Logger(false)]
        public Guid? EndorserResumptionDepartmentId { get; set; }

        [MaxLength(4000)]
        public string Checklist { get; set; }

        [MaxLength(255)]
        public string OtherChecklists { get; set; }

        [MaxLength(100)]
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

        public virtual ICollection<Finding> Findings { get; set; }

        public virtual ICollection<ActionItem> ActionItems { get; set; }

        public virtual ICollection<NearMissReport> NearMissReports { get; set; }

        public virtual ICollection<UAUCReportChecklist> UAUCReportChecklists { get; set; }

        public virtual ICollection<UAUCReportActivity> UAUCReportActivities { get; set; }

        public virtual ICollection<UAUCAnalyticRid> UAUCAnalyticRids { get; set; }

        public virtual ICollection<UAUCReportOtherObserver> UAUCReportOtherObservers { get; set; }

        public virtual ICollection<UAUCInvestigation> UAUCInvestigations { get; set; }
        public virtual ICollection<UAUCRootCauseCategory> UAUCRootCauseCategories { get; set; }

        // Add Safe Act
        public bool IsSafeAct { get; set; }

        public bool IsRegisteredUser { get; set; }

        public string ActionTaken { get; set; }

        public Guid? CompanyId { get; set; }

        [Logger("Sponsoring Department", false)]
        [ForeignKeyLogger("MDLocation", "Name")]
        public Guid? SponsoringDepartmentId { get; set; }
        [ForeignKey("SponsoringDepartmentId")]
        public virtual MDLocation SponsoringDepartment { get; set; }

        [MaxLength(36)]
        public string CompanyOid { get; set; }

        [MaxLength(255)]
        public string OracleCompanyName { get; set; } // Store for export Excel faster

        public bool IsExternalReporter { get; set; }

        public Guid? ReporterId { get; set; }
        [ForeignKey("ReporterId")]
        public virtual ApplicationUser ReporterUser { get; set; }

        public Guid MDEnterpriseId { get; set; }
        [ForeignKey("MDEnterpriseId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? BuId { get; set; }
        [ForeignKey("BuId")]
        public virtual MDEnterprise Bu { get; set; }

        public Guid? MDSWACategoryId { get; set; }
        [ForeignKey("MDSWACategoryId")]
        public virtual MDSWACategory SWACategory { get; set; }

        public Guid? LevelId { get; set; }
        [ForeignKey("LevelId")]
        public virtual EnumerationItem Level { get; set; }

        public bool? IsSyncFromUhse { get; set; }

        public bool? IsFromMobile { get; set; }

        public Guid? TenantCareUserId { get; set; }

        public bool? IsHse { get; set; }

        public bool? IsOfflineMode { get; set; }

        public int? NumberOfPeopleObserved { get; set; }

        public string ActivityPerformedBy { get; set; }

        [MaxLength(256)]
        [Logger("Remark")]
        public string Remark { get; set; }

        public string Company { get; set; }

        public bool? IsProcessArea { get; set; }

        //public bool? IsMarkedAsDelete { get; set; }

        //public bool? IsMarkedAsRead { get; set; }

        public Guid? RejectedById { get; set; }
        [ForeignKey("RejectedById")]
        public virtual ApplicationUser RejectedBy { get; set; }

        public DateTime? RejectedDate { get; set; }

        public string ReasonForRejection { get; set; }

        public string ActivityNames { get; set; } // UAUC Insight - caculate. ex: ";Not Applicable ;General Housekeeping/Cleaning;"

        public string ParentChecklistNames { get; set; } // UAUC Insight - caculate. ex: ";Checklist1;Checklist2;"

        // History tracking
        [NotMapped]
        public string ObjectName
        {
            get
            {
                return ReportNo;
            }
        }
        [NotMapped]
        public IHistoryTracker ParentObject
        {
            get
            {
                return null;
            }
        }

        public string Status { get; set; }

        public bool IsWFH { get; set; }

        public bool IsStaff { get; set; } // Caculation Field
        public string ClosureRemark { get; set; }
        public bool? IsNearRepeat { get; set; }
        public Guid? SubDepartmentId { get; set; }
        [ForeignKey("SubDepartmentId")]
        public virtual MDLocation SubDepartment { get; set; }

        public Guid? LocationPdtId { get; set; }
        [ForeignKey("LocationPdtId")]
        public virtual MDLocation LocationPdt { get; set; }

        public Guid? MDEnterprisePdtId { get; set; }
        [ForeignKey("MDEnterprisePdtId")]
        public virtual MDEnterprise OpuPdt { get; set; }

        public Guid? BuPdtId { get; set; }
        [ForeignKey("BuPdtId")]
        public virtual MDEnterprise BuPdt { get; set; }

        public int CountSendEmail { get; set; }
        public DateTime? SubmitDateSendEmail { get; set; }

        public string AiscObservationSource { get; set; }
        public string AiscAttachment { get; set; }
        public bool? IsHighPotential { get; set; }
        [Logger("Investigation Details Root Cause")]
        public string InvestigationRootCause { get; set; }

        public Guid? TypeOfEmergencyResponseId { get; set; }
        [ForeignKey("TypeOfEmergencyResponseId")]
        public virtual MDTypeOfEmergencyResponse TypeOfEmergencyResponse { get; set; }
        public Guid? LocationImId { get; set; }
        public Guid? IncidentId { get; set; }
        public string IncidentNo { get; set; }
        public string ObserverEmail { get; set; }
        public bool? IsZezoViolation { get; set; }
        public Guid? ZetoRuleId { get; set; }
        public bool? IsResolveMySelf { get; set; }
        public bool? IsGeneratedByPublicForm { get; set; }
    }
}

