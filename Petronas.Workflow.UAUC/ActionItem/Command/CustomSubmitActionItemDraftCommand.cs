using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Command
{
    public class CustomSubmitActionItemDraftCommand : WorkflowStateCommandBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomSubmitActionItemDraftCommand(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Command ");
        }

        public override async Task<string> GetNextCustomStateInternalName()
        {
            var completionStatusId =
                Guid.Parse(Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "CompletionStatusId")));
            var enumerationItem = await UnitOfWork.EnumerationItemRepository.GetQuery()
                .FirstOrDefaultAsync(c => c.Id == completionStatusId);
            if (enumerationItem != null &&
                enumerationItem.Name.Equals(Constant.UAUC.EnumerationItemName.ActionCompletionStatus.Completed))
            {
                return Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification;
            }

            return string.Empty;
        }

        public override async Task<bool> AllowedCommand()
        {
            var uaucReportId =
                Guid.Parse(Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId")));
            var actionItemId = RecordId;

            var isAnyActionItems = await UnitOfWork.ActionItemRepository
                .GetQuery(t => t.UAUCReportId == uaucReportId && t.Id != actionItemId).AnyAsync();

            return !isAnyActionItems;
        }

        public override async Task<string> PostCommandExecution()
        {
            var findingId = await UnitOfWork.ActionItemRepository.GetQuery(t => t.Id == RecordId).Select(t => t.FindingId)
                .FirstOrDefaultAsync();
            var finding = await UnitOfWork.FindingRepository.GetByIdAsync(findingId);
            if (finding.Status != Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open)
            {
                var wfBase = new WorkflowConfigurationBase(ComponentContext);
                await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCFinding,
                    Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open, finding.Id,
                    new WorkflowExecutionParam
                    {
                        RecordId = finding.Id,
                        UpdatingData = finding,
                        Title = finding.FindingDetails,
                        ReferenceNo = string.Format(
                            Constant.UAUC.ReferenceNoFormat.FindingNo, finding.UAUCReport.ReportNo,
                            finding.RunningNumber),
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            finding.Status = state.DisplayName;
                            return "";
                        }
                    });

                UnitOfWork.FindingRepository.IntegrationJobLog(Constant.TableName.Finding, finding.Id);
                await UnitOfWork.SaveChangesAsync();
            }

            return string.Empty;
        }
    }
}
