using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.State
{
    public class CustomImplementationState : WorkflowStateBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomImplementationState(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom State ");
        }

        protected override async Task<bool> IsForceInvoke()
        {
            return true;
        }

        protected override bool IsLogHistory()
        {
            return false;
        }
    }
}
