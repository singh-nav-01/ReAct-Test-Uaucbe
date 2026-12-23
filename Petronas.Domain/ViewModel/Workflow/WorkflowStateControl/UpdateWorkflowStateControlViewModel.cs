using Petronas.Core.Common;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowStateControl
{
    public class UpdateWorkflowStateControlViewModel
    {
        public Guid Id { get; set; }

        public WorkflowControlAccessMode AccessMode { get; set; }

        public int Order { get; set; }

        public string CustomImplementation { get; set; }

        public List<Guid> WorkflowActorIds { get; set; }

    }
}
