using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Control
{
    public class CustomControl : WorkflowControlBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomControl(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Command ");
        }

        public override async Task<bool> IsAllowed()
        {
            bool isAllowed = await base.IsAllowed();
            // Check current user has role in AllowedUserRoles
            return isAllowed;
        }

    }
}
