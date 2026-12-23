using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Command
{
    public class CustomSaveActionItemToPendingVerificationCommand : WorkflowStateCommandBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomSaveActionItemToPendingVerificationCommand(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Submit Command ");
        }

        public override async Task<string> GetNextCustomStateInternalName()
        {

            var completedStatusId = (Guid)GetPropValue(WorkflowExecutionParam.UpdatingData, "CompletionStatusId");
            var completedStatus = UnitOfWork.EnumerationItemRepository.GetQuery().FirstOrDefault(c => c.Id == completedStatusId).Name;
            if (completedStatus == Constant.EnumerationItem.Completed)
            {
                return Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification;
            }
            else
            {
                return string.Empty;
            }
        }

        public override bool IsCompleteTask()
        {
            var completedStatusId = (Guid)GetPropValue(WorkflowExecutionParam.UpdatingData, "CompletionStatusId");
            var completedStatus = UnitOfWork.EnumerationItemRepository.GetQuery().FirstOrDefault(c => c.Id == completedStatusId).Name;
            if (completedStatus == Constant.EnumerationItem.Completed)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
