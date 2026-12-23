using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Command
{
    public class CustomSubmitCommand : WorkflowStateCommandBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomSubmitCommand(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Command ");
        }

        public override async Task<string> GetNextCustomStateInternalName()
        {
            var completionStatusId = Guid.Parse(Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "CompletionStatusId")));
            var enumerationItem = UnitOfWork.EnumerationItemRepository.GetQuery().FirstOrDefault(c => c.Id == completionStatusId);
            if (enumerationItem != null && enumerationItem.Name.Equals(Constant.UAUC.EnumerationItemName.ActionCompletionStatus.Completed))
            {
                return Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification;
            }
            return string.Empty;
        }
    }
}
