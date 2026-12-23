using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Command
{
    public class CustomRequestRevisedDueDateCommand : WorkflowStateCommandBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomRequestRevisedDueDateCommand(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Command ");
        }

        public override async Task<bool> AllowedCommand()
        {
            var actionItem = UnitOfWork.ActionItemRepository.GetById(RecordId);
            if (actionItem.HasApprovedRevisedDueDate)
            {
                return false;
            }
            return true;
        }
    }
}
