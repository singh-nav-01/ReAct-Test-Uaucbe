using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Model.Entities.Workflow;
using System.Linq;

namespace Petronas.Workflow.UAUC.ActionItem.Task
{
    public class ActionItemDraftTask : ActionItemCustomTaskBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public ActionItemDraftTask(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Action Item Draft Task Task ");

        }

        public override bool IsSendTask()
        {
            var recordId = WorkflowExecutionParam.RecordId;
            var actionItem = GetActionItem(recordId);
            if (actionItem == null)
            {
                return false;
            }

            var uaucReport = GetUaucReport(actionItem.UAUCReportId);
            if (uaucReport == null)
            {
                return false;
            }

            var finding = GetFinding(actionItem.FindingId);

            var workflowInstance = UnitOfWork.WorkflowInstanceRepository.GetQuery(x => x.RecordId == recordId).FirstOrDefault();
            WorkflowState workflowState = null;
            if (workflowInstance != null)
            {
                workflowState = UnitOfWork.WorkflowStateRepository.GetQuery().FirstOrDefault(x => x.Id == workflowInstance.WorkflowStateId);
            }

            return finding != null && workflowState?.DisplayName != Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft;
        }


    }
}
