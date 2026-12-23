using System.Collections.Generic;

namespace Petronas.Workflow.Model.ExecutionViewModel
{
    public class WorkflowTaskExecutionViewModel
    {
        public string RequiredAction { get; set; }
        public string CustomImplementation { get; set; }

        public string WorkflowStateDisplayName { get; set; }

        public string UrlForDetail { get; set; }
        public IEnumerable<WorkflowActorExecutionViewModel> Actors { get; set; }
    }
}
