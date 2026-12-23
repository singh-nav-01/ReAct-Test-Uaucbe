using Petronas.Core.Command;
using Petronas.Core.Common;
using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowControl
{
    public class CreateWorkflowControlCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public WorkflowControlType Type { get; set; }
        public Guid WorkflowConfigurationId { get; set; }
    }
}
