using Petronas.Core.ViewModel;

namespace Petronas.Workflow.Model
{
    public class BaseWorkflowViewModel : BaseGetViewModel
    {
        public WorkflowViewModel Workflow { get; set; }
    }
}