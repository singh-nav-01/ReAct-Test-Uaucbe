using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowConfiguration
{
    public class CheckCanDeleteWorkflowConfigurationCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
