using Petronas.Core.Common;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowStateControl
{
    public class CreateWorkflowStateControlViewModel
    {
        public Guid Id { get; set; }

        public Guid WorkflowControlId { get; set; }

        public Guid WorkflowStateId { get; set; }

        public WorkflowControlAccessMode AccessMode { get; set; }

        public int Order { get; set; }

        public string CustomImplementation { get; set; }

        public List<Guid> WorkflowActorIds { get; set; }

    }
}
