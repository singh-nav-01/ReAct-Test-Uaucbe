using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class CreateActionItemCommand
    {
        #region Properties
        public Guid Id { get; set; }

        public Guid UAUCReportId { get; set; }

        public Guid FindingId { get; set; }

        public string ActionItemNo { get; set; }

        public string ActionDescription { get; set; }

        public string ActionItemWorkflowStatus { get; set; }

        public Guid ActionItemTypeId { get; set; }

        public Guid ActionType { get; set; }

        public List<Guid> LocationIds { get; set; }

        public List<Guid> ORCFIds { get; set; }

        public string Recommendations { get; set; }

        public Guid PriorityId { get; set; }

        public DateTime DueDate { get; set; }

        public Guid? ActionPartyId { get; set; }

        public Guid? ActionPartyDepartmentId { get; set; }

        public string CompletionRemark { get; set; }

        public Guid CompletionStatusId { get; set; }

        public List<Guid> OherActionPartyIds { get; set; }

        public Guid? ActionVerifierId { get; set; }

        public Guid? ActionVerifierDepartmentId { get; set; }

        public Guid AdditionalActionVerifierIds { get; set; }

        public string ActionItemStatus { get; set; }

        public Guid? ReassignedActionPartyId { get; set; }

        public List<Guid> AttachmentIds { get; set; }

        public DateTime? CompletionDate { get; set; }

        public DateTime? RevisedDueDate { get; set; }

        public Guid CommandId { get; set; }

        #endregion

        #region actionparty
        public string ActionPartyUserName { get; set; }
        public string ActionPartyDisplayName { get; set; }
        public string ActionPartyEmail { get; set; }
        public string ActionPartyFirstName { get; set; }
        public string ActionPartyLastName { get; set; }
        #endregion

        #region actionVerify
        public string ActionVerifyUserName { get; set; }
        public string ActionVerifyDisplayName { get; set; }
        public string ActionVerifyEmail { get; set; }
        public string ActionVerifyFirstName { get; set; }
        public string ActionVerifyLastName { get; set; }
        #endregion

        #region Finding 
        public Guid FindingCategoryId { get; set; }
        public string FindingDetails { get; set; }
        #endregion
    }
}