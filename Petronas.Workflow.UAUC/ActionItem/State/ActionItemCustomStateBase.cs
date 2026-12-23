using Autofac;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System.Linq;

namespace Petronas.Workflow.UAUC.ActionItem.State
{
    public class ActionItemCustomStateBase : WorkflowStateBase
    {
        public ActionItemCustomStateBase(IComponentContext context) : base(context)
        {
        }

        public async System.Threading.Tasks.Task CloseUAUCReport()
        {
            var actionItem = UnitOfWork
                .ActionItemRepository
                .GetQuery()
                .FirstOrDefault(c => c.Id == RecordId);
            if (actionItem != null && actionItem.Finding != null)
            {
                var actionItemIds = actionItem.Finding.ActionItems.Where(c => c.Id != RecordId).Select(c => c.Id);

                var isFindingClosed = UnitOfWork.WorkflowInstanceRepository
                    .GetQuery(c => actionItemIds.Contains(c.RecordId))
                    .All(t => t.WorkflowState.DisplayName.Equals(Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled)
                                                       || t.WorkflowState.DisplayName.Equals(Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified));


                if (isFindingClosed || !actionItemIds.Any())
                {
                    var wfBase = new WorkflowConfigurationBase(ComponentContext);
                    await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCFinding, Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Closed, actionItem.Finding.Id, new WorkflowExecutionParam
                    {
                        RecordId = actionItem.Finding.Id,
                        UpdatingData = actionItem.Finding,
                        Title = actionItem.Finding.FindingDetails,
                        ReferenceNo = string.Format(Constant.UAUC.ReferenceNoFormat.FindingNo, actionItem.Finding.UAUCReport.ReportNo, actionItem.Finding.RunningNumber),
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            actionItem.Finding.Status = state.DisplayName;
                            return "";
                        }
                    });

                    var findingIds = actionItem.Finding.UAUCReport.Findings.Where(c => c.Id != actionItem.FindingId).Select(c => c.Id);
                    var isUAUCReportClosed = UnitOfWork.WorkflowInstanceRepository
                   .GetQuery(c => findingIds.Contains(c.RecordId))
                   .All(t => t.WorkflowState.DisplayName.Equals(Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Closed));

                    if (isUAUCReportClosed || !findingIds.Any())
                    {
                        await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCReport, Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Closed, actionItem.Finding.UAUCReport.Id, new WorkflowExecutionParam
                        {
                            RecordId = actionItem.Finding.UAUCReport.Id,
                            UpdatingData = actionItem.Finding.UAUCReport,
                            Title = actionItem.Finding.UAUCReport.Observation,
                            ReferenceNo = actionItem.Finding.UAUCReport.ReportNo,
                            OnPostCommandExecution = (recordId, wfCommand, state) =>
                            {
                                actionItem.Finding.UAUCReport.Status = state.DisplayName;
                                return "";
                            }
                        });
                    }
                }

            }
            await UnitOfWork.SaveChangesAsync();
        }
    }
}
