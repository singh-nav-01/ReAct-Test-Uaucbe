using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowStateEmailAuthorize
{
    public class WorkflowStateEmailAuthorizeViewModel
    {
        public Guid Id { get; set; }

        public Guid WorkflowStateEmailId { get; set; }

        public Guid WorkflowActorId { get; set; }
    }
}
