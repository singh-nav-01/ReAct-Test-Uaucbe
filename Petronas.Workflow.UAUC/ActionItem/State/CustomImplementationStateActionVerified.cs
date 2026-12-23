using Autofac;
using log4net;

namespace Petronas.Workflow.UAUC.ActionItem.State
{
    public class CustomImplementationStateActionVerified : ActionItemCustomStateBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomImplementationStateActionVerified(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom State ");
        }

        public override async System.Threading.Tasks.Task PostStateExecutionAsync()
        {
            await CloseUAUCReport();
        }

    }
}
