using Autofac;
using log4net;
using Petronas.Workflow.Base;

namespace Petronas.Workflow.UAUC.ActionItem.Task
{
    public class CustomImplementationTask : WorkflowTaskBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomImplementationTask(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Task ");

        }

        public override bool IsSendTask()
        {
            return true;
        }
    }
}
