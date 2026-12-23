using Petronas.Core.Common;
using System;

namespace Petronas.Domain.ViewModel.MyTask
{
    public class MyTaskRemindItemViewModel
    {
        public string Ref { get; set; }
        public string Status { get; set; }
        public string Title { get; set; }
        public string To { get; set; }
        public string RequiredAction { get; set; }
        public string DateSubmittedDisplay => SubmittedDate.HasValue ? SubmittedDate.Value.ToString(Constant.DdMmYyyy) : string.Empty;
        public string DueDateDisplay => DueDate.HasValue ? DueDate.Value.ToString(Constant.DateFormatDdMmmYyyy) : string.Empty;

        public DateTime? DueDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public Guid Id { get; set; }
        public Guid? EndorserId { get; set; }
        public Guid? ResumptionAuthorityId { get; set; }
        public Guid? ReporterId { get; set; }
        public Guid? ActionPartyId { get; set; }
        //public Guid? ReassignmentApproverId { get; set; }
        public Guid? ActionVerifierId { get; set; }
        public int? RunningNumber { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsRecorsActionItem { get; set; }
        public Guid? FindingId { get; set; }
        public string Url { get; set; }
        public int CountSendEmail { get; set; }
        public DateTime? SubmitDateSendEmail { get; set; }

        public bool? StopWork { get; set; }
        public string LevelName { get; set; }

        public bool IsHiddenSendEmail
        {
            get
            {
                var status = false;

                if (Status == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingReassignActionPartyApproval ||
                    Status == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingRevisedDueDateApproval ||
                    Status == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification)
                {
                    if (DateTime.Compare(UpdatedAt.AddHours(23).AddMinutes(59).AddSeconds(59), DateTime.Now) > 0)
                        status = true;
                }
                else
                {
                    if (SubmittedDate.HasValue && DateTime.Compare(SubmittedDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59), DateTime.Now) > 0)
                        status = true;
                    else if (SubmitDateSendEmail.HasValue && DateTime.Compare(SubmitDateSendEmail.Value.AddHours(23).AddMinutes(59).AddSeconds(59), DateTime.Now) > 0)
                        status = true;
                }

                return status;
            }
        }
    }
}
