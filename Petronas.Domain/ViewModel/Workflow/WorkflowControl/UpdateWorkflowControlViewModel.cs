using Petronas.Core.Common;
using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowControl
{
    public class UpdateWorkflowControlViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public WorkflowControlType Type { get; set; }

        public Guid WorkflowConfigurationId { get; set; }

    }
}
