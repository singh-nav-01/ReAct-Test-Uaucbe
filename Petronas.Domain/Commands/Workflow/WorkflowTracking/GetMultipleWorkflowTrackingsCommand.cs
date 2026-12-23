using Petronas.Domain.ViewModel;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Workflow.WorkflowTracking
{
    public class GetMultipleWorkflowTrackingsCommand : SearchCommand
    {
        public List<WorkflowWorkflowTrackingModel> ListModels { get; set; }
    }
}
