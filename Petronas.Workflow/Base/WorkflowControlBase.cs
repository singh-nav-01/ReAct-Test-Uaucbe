using Autofac;
using Petronas.Workflow.Model.ExecutionViewModel;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class WorkflowControlBase : InformationBase
    {
        public WorkflowStateControlExecutionViewModel Control { get; set; }

        public WorkflowControlBase(IComponentContext container) : base(container)
        {
        }

        public virtual async Task<bool> IsAllowed()
        {
            return true;
        }
    }
}
