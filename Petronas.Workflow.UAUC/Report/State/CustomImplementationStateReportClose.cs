using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System.Data.Entity;
using System.Linq;

namespace Petronas.Workflow.UAUC.Report.State
{
    public class CustomImplementationStateReportClose : WorkflowStateBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        private readonly IComponentContext _componentContext;
        public CustomImplementationStateReportClose(IComponentContext context, IComponentContext componentContext) : base(context)
        {
            _componentContext = componentContext;
        }

        public override async System.Threading.Tasks.Task PostStateExecutionAsync()
        {
            var entity = await UnitOfWork.UAUCReportRepository.GetByIdAsync(RecordId);

            var isHasFinding = await UnitOfWork.FindingRepository.GetQuery().AnyAsync(c => c.UAUCReportId == RecordId);
            var lstActionItem = await UnitOfWork.ActionItemRepository.GetQuery().Where(c => c.UAUCReportId == RecordId).ToListAsync();

            if (!isHasFinding && lstActionItem.Any() && lstActionItem != null)
            {
                var wfBase = new WorkflowConfigurationBase(_componentContext);
                foreach (var act in lstActionItem)
                {
                    await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCActionItem, Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft, act.Id, new WorkflowExecutionParam
                    {
                        RecordId = act.Id,
                        UpdatingData = act,
                        Title = act.ActionDescription,
                        ReferenceNo = GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, entity.ReportNo, act.RunningNumber),
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            act.Status = state.DisplayName;
                            return "";
                        }
                    });

                    UnitOfWork.ActionItemRepository.Delete(c => c.Id == act.Id);
                }
                await UnitOfWork.SaveChangesAsync();

            }
        }

        public static string GetTitleByUaucNumber(string constant, string reportNo, int runningNumber)
        {
            return !string.IsNullOrWhiteSpace(reportNo) &&
                   reportNo != Constant.System.SystemGeneratedOnSave
                ? string.Format(constant, reportNo, runningNumber)
                : Constant.System.SystemGeneratedOnSave;
        }
    }
}
