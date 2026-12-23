using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowTracking
{
    public class GetWorkflowTrackingsCommand : SearchCommand
    {
        public Guid RecordId { get; set; }
    }
}
