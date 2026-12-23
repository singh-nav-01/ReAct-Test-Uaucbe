using Petronas.Core.Common;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.FindingActionItem
{
    public class ActionItemViewModel : BaseWorkflowViewModel
    {
        public string ActionItemNo
        {
            get
            {
                return RunningNumber > 0
                    ? string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, UAUCReportNo, RunningNumber)
                    : Constant.System.SystemGeneratedOnSave;
            }
        }

        public string ActionStatus { get; set; }

        public string CompletionStatus { get; set; }

        public string UAUCReportNo { get; set; }

        public string ActionDescription { get; set; }

        public Guid? ActionType { get; set; }

        public Guid? ActionItemPriorityId { get; set; }

        public DateTime? DueDate { get; set; }

        public string DueDateDisplay =>
            DueDate.HasValue ? DueDate.Value.ToString(Constant.DateFormatExcel) : string.Empty;

        public string PriorityDisplay { get; set; }

        public Guid? ActionPartyId { get; set; }

        public string ActionPartyDisplayName { get; set; }

        public Guid? ActionPartyDepartmentId { get; set; }

        public Guid? ActionVerifierId { get; set; }

        public string ActionVerifierDisplayName { get; set; }

        public Guid? ActionVerifierDepartmentId { get; set; }

        public DateTime? RevisedDueDate { get; set; }
        public string RevisedDueDateDisplay =>
           RevisedDueDate.HasValue ? RevisedDueDate.Value.ToString(Constant.DateFormatExcel) : string.Empty;

        public Guid FindingId { get; set; }

        public Guid UAUCReportId { get; set; }

        public string Recommendation { get; set; }

        public bool CanDelete { get; set; }

        public string SubmittedByDisplayName { get; set; }

        public DateTime SubmittedDate { get; set; }

        public string SubmittedDateDisplay { get; set; }

        public List<Guid> LocationIds { get; set; }

        public DateTime? CompletionDate { get; set; }

        public Guid? CompletionStatusId { get; set; }

        public int RunningNumber { get; set; }

        public IEnumerable<Guid> SelectedORCFIds { get; set; }

        public IEnumerable<Guid> SelectedLocationIds { get; set; }

        public Guid WorkflowInstanceParentId { get; set; }
        public Guid? EndorserId { get; set; }
        public string CompletionRemark { get; set; }
        public Guid? ReassignedActionPartyId { get; set; }
        public Guid MDEnterpriseId { get; set; }
        public Guid? ReassignmentApproverId { get; set; }
        public string SubmittedDateUtc { get; set; }

        #region Finding
        public Guid FindingCategoryId { get; set; }
        public string FindingDetails { get; set; }

        public string FindingNo
        {
            get
            {
                return string.Format(Constant.UAUC.ReferenceNoFormat.FindingNo, !string.IsNullOrEmpty(UAUCReportNo) ? UAUCReportNo : string.Empty,
                    FindingRunningNumber);
            }
        }

        public int FindingRunningNumber { get; set; }

        public PopupObserverViewModel ActionParty { get; set; }
        public PopupObserverViewModel ActionVerifier { get; set; }
        public string FindingStatus { get; set; }
        #endregion
    }
}
