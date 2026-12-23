using Autofac;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class WorkflowParamBase : InformationBase
    {
        public WorkflowParamBase(IComponentContext container) : base(container)
        {
        }

        public virtual async Task<object> DataModel()
        {
            return null;
        }
    }
}
