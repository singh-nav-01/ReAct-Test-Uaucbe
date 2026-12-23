using Autofac;
using log4net;
using Petronas.Core.Common;
using System.Data.Entity;
using System.Linq;

namespace Petronas.Workflow.UAUC.ActionItem.State
{
    public class CustomImplementationStateActionCancelled : ActionItemCustomStateBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomImplementationStateActionCancelled(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom State ");
        }

        public override async System.Threading.Tasks.Task PostStateExecutionAsync()
        {
            // change Completion Status to Cancelled
            var cancellation = await UnitOfWork.EnumerationRepository
                .GetQuery(c => c.Name.Equals(Constant.Enumeration.UAUCActionCompletionStatus))
                .Select(m => m.EnumerationItems.FirstOrDefault(t => t.Name.Equals(Constant.UAUC.EnumerationItemName.ActionCompletionStatus.Cancelled)))
                .FirstOrDefaultAsync();

            if (cancellation != null)
            {
                var entity = await UnitOfWork.ActionItemRepository.GetByIdAsync(WorkflowExecutionParam.RecordId);
                entity.CompletionStatusId = cancellation.Id;
            }

            // check close uauc
            await CloseUAUCReport();
        }

    }
}
