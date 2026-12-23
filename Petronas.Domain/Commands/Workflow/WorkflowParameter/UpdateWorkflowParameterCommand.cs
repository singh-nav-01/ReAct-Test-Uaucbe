using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowParameter
{
    public class UpdateWorkflowParameterCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ParameterValue { get; set; }
        public string CustomImplementation { get; set; }
        public Guid WorkflowConfigurationId { get; set; }
    }
}
