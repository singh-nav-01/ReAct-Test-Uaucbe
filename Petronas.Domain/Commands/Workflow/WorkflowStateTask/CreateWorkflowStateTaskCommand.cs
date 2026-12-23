using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Workflow.WorkflowStateTask
{
    public class CreateWorkflowStateTaskCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string UrlForDetail { get; set; }
        public string RequiredAction { get; set; }
        public string CustomImplementation { get; set; }
        public Guid WorkflowStateId { get; set; }
        public List<Guid> WorkflowActorIds { get; set; }
    }
}
