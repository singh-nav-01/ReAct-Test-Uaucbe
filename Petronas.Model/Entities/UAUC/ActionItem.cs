using Petronas.Core.Common;
using Petronas.Model.Entities.Identity;
using Petronas.Model.NotMapping.HistoryTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Logger("Action Item")]
    [Table("ActionItem")]
    [Serializable]
    public class ActionItem : WorkflowEntityBase, ISingleEnterpriseBase, IHistoryTracker
    {
        public int RunningNumber { get; set; }

        [NotMapped]
        public string ActionItemNo
        {
            get
            {
                return Finding != null
                    ? (!string.IsNullOrWhiteSpace(Finding.UAUCReport.ReportNo)
                       && Finding.UAUCReport.ReportNo != Constant.System.SystemGeneratedOnSave
                        ? string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, Finding.UAUCReport.ReportNo, RunningNumber)
                        : Constant.System.SystemGeneratedOnSave)
                    : !string.IsNullOrWhiteSpace(UAUCNumber) && UAUCNumber != Constant.System.SystemGeneratedOnSave
                        ? string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, UAUCNumber, RunningNumber)
                        : Constant.System.SystemGeneratedOnSave;
            }
        }

        public Guid FindingId { get; set; }

        [ForeignKey("FindingId")]
        public virtual Finding Finding { get; set; }

        public Guid UAUCReportId { get; set; }
        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        [NotMapped]
        public string UAUCNumber { get; set; }

        [Logger("Action Description")]
        public string ActionDescription { get; set; }

        [Logger("Action Type", false)]
        [ForeignKeyLogger("EnumerationItem", "Name")]
        public Guid ActionTypeId { get; set; }

        [Logger("Recommendations")]
        public string Recommendation { get; set; }

        [MaxLength(4000)]
        [Logger("Share to External Location")]
        public string ShareToExternalLocation { get; set; }

        [MaxLength(4000)]
        [Logger("Share to Internal Location")]
        public string ShareToInternalLocation { get; set; }

        [Logger("Priority", false)]
        [ForeignKeyLogger("Priority", "Name")]
        public Guid PriorityId { get; set; }

        [Logger("Due Date", Constant.DateTimeFormat)]
        public DateTime DueDate { get; set; }

        [Logger("Revised Due Date", Constant.DateTimeFormat)]
        public DateTime? RevisedDueDate { get; set; }

        [MaxLength(255)]
        [Logger("Action Party", true, null, true)]
        public string ActionParty { get; set; }

        [Logger(false)]
        public Guid? ActionPartyId { get; set; }
        [ForeignKey("ActionPartyId")]
        public virtual ApplicationUser ActionPartyUser { get; set; }

        [Logger(false)]
        public Guid? ActionPartyDepartmentId { get; set; }

        [MaxLength(4000)]
        [Logger("Other Action Party(s)")]
        public string OtherActionParties { get; set; }

        [MaxLength(255)]
        [Logger("Reassigned Action Party", true, null, true)]
        public string ReassignedActionParty { get; set; }

        [Logger(false)]
        public Guid? ReassignedActionPartyId { get; set; }
        [ForeignKey("ReassignedActionPartyId")]
        public virtual ApplicationUser ReassignedActionPartyUser { get; set; }

        [MaxLength(255)]
        public string ReassignmentApprover { get; set; }

        [MaxLength(255)]
        [Logger("Action Verifier", true, null, true)]
        public string ActionVerifier { get; set; }

        [Logger("Action Item Status", false)]
        [ForeignKeyLogger("EnumerationItem", "Name")]
        public Guid CompletionStatusId { get; set; }

        [Logger("Completion Remark(s)")]
        public string CompletionRemark { get; set; }

        [Logger("Completion Date", Constant.DateTimeFormat)]
        public DateTime? CompletionDate { get; set; }

        public Guid? SubmittedBy { get; set; }

        [Logger("Submitted Date", Constant.DateTimeFormat)]
        public DateTime? SubmittedDate { get; set; }

        [DefaultValue(false)]
        public bool HasApprovedRevisedDueDate { get; set; }

        public Guid? PreStateId { get; set; }

        [Logger(false)]
        public Guid? ActionVerifierId { get; set; }
        [ForeignKey("ActionVerifierId")]
        public virtual ApplicationUser ActionVerifierUser { get; set; }

        [Logger(false)]
        public Guid? ActionVerifierDepartmentId { get; set; }

        [Logger(false)]
        public Guid? ReassignmentApproverId { get; set; }
        [ForeignKey("ReassignmentApproverId")]
        public virtual ApplicationUser ReassignmentApproverUser { get; set; }

        public Guid WorkflowInstanceId { get; set; }

        public bool IsVerified { get; set; }

        public Guid MDEnterpriseId { get; set; }

        public virtual ICollection<ActionItemOtherActionParty> ActionItemOtherActionParties { get; set; }

        public virtual ICollection<ActionItemRecommendedLocation> ActionItemRecommendedLocations { get; set; }

        public virtual ICollection<ActionVerifier> ActionVerifiers { get; set; }

        [NotMapped]
        public string ObjectName
        {
            get
            {
                return ActionItemNo;
            }
        }
        public IHistoryTracker ParentObject
        {
            get
            {
                return Finding;
            }
        }

        public int CountSendEmail { get; set; }
        public DateTime? SubmitDateSendEmail { get; set; }
    }
}
