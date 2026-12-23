using Autofac;
using log4net;
using Petronas.Core.Common;
using System.Linq;

namespace Petronas.Workflow.UAUC.ActionItem.Task
{
    public class ActionPendingReassignApprovalForLevel1Task : ActionItemCustomTaskBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public ActionPendingReassignApprovalForLevel1Task(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Action Pending Reassign Approval For Level 1 Task ");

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
            var status = UnitOfWork.WorkflowInstanceRepository.GetQuery(x => x.RecordId == recordId).FirstOrDefault();
            var workflowState = UnitOfWork.WorkflowStateRepository.GetQuery().FirstOrDefault(x => x.Id == status.WorkflowStateId);
            return finding != null && workflowState?.DisplayName != Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft;
        }


    }
}
