using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Workflow.WorkflowStateControl
{
    public class CreateMultipleWorkflowStateControlCommand : ICommand
    {
        public Guid WorkflowStateId { get; set; }
        public List<Guid> ListWorkflowControlIds { get; set; }
    }
}
