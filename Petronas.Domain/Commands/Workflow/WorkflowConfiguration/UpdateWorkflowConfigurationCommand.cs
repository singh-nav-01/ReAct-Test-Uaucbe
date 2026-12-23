using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowConfiguration
{
    public class UpdateWorkflowConfigurationCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
