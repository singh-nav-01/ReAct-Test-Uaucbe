using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class FindingServiceModel
    {
        public IEnumerable<ActionItemServiceModel> ActionItemList { get; set; }
        public string FindingCategory { get; set; }

        public string FindingNo { get; set; }

        [NotMapped]
        public string FindingRuningNumber { get; set; }

        public string FindingDetails { get; set; }
        [IgnoreDataMember]
        public Guid? FindingCategoryId { get; set; }

        //Refer to workflow on common database
        public string Status { get; set; }
    }

    public class ActionItemServiceModel
    {
        public string Priority { get; set; }
        public string ActionItemType { get; set; }

        public string Submitter { get; set; }

        public string ActionItemNo { get; set; }

        [NotMapped]
        public string ActionItemRuningNumber { get; set; }

        [IgnoreDataMember]
        public Guid? PriorityId { get; set; }

        public string ActionItemTitle { get; set; }
        [IgnoreDataMember]
        public Guid? ActionType { get; set; }

        public string ActionDescription { get; set; }

        public DateTime? DueDate { get; set; }

        public DateTime? RevisedDueDate { get; set; }

        public string ActionPartyName { get; set; }

        public string ReassignedActionPartyId { get; set; }

        public string ActionVerifierName { get; set; }
        [IgnoreDataMember]
        public Guid? CompletionStatusId { get; set; }

        public string CompletionStatusName { get; set; }

        public DateTime? CompletionDate { get; set; }

        public string CompletionRemark { get; set; }

        public int CompletionPercent { get; set; }

        [IgnoreDataMember]
        public string SubmittedBy { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public string Recommendation { get; set; }

        public string Status { get; set; }
    }
}
