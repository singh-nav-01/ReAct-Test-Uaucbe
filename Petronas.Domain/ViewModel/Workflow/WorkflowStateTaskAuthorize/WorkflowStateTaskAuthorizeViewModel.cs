using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowStateTaskAuthorize
{
    public class WorkflowStateTaskAuthorizeViewModel
    {
        public Guid Id { get; set; }

        public Guid WorkflowStateTaskId { get; set; }

        public Guid WorkflowActorId { get; set; }
    }
}
