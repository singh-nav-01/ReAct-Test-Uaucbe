using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration
{
    public class UpdateWorkflowConfigurationViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public List<Guid> Ids { get; set; }

    }
}
