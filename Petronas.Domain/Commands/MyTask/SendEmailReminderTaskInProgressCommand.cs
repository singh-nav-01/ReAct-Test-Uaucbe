using System;

namespace Petronas.Domain.Commands.MyTask
{
    public class SendEmailReminderTaskInProgressCommand
    {
        public string Ref { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }

        public string Title { get; set; }
        public string To { get; set; }
        public string RequiredAction { get; set; }
        public string DateSubmittedDisplay { get; set; }
        public string DueDateDisplay { get; set; }

        public DateTime? DueDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public Guid Id { get; set; }
        public Guid? EndorserId { get; set; }
        public Guid? ResumptionAuthorityId { get; set; }
        public Guid? ReporterId { get; set; }
        public Guid? ActionPartyId { get; set; }
        public Guid? ReassignmentApproverId { get; set; }
        public Guid? ActionVerifierId { get; set; }
        public int? RunningNumber { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsRecorsActionItem { get; set; }
        public Guid? FindingId { get; set; }
        public string Url { get; set; }
    }
}
