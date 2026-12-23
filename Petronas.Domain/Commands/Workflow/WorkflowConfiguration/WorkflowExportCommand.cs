using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Workflow.WorkflowConfiguration
{
    public class WorkflowExportCommand : ICommand
    {
        public List<Guid> WorkflowConfigurationIds { get; set; }
    }
}