using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Command
{
    public class CustomRevertActionItemCancellationCommand : WorkflowStateCommandBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomRevertActionItemCancellationCommand(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Command ");
        }

        public override async Task<string> GetNextCustomStateInternalName()
        {
            var preState = UnitOfWork.WorkflowHistoryRepository.GetQuery()
                .Where(a => a.RecordId.Equals(WorkflowExecutionParam.RecordId)).OrderByDescending(t => t.InsertedAt).FirstOrDefault().FromState;
            return preState;
        }
    }
}
