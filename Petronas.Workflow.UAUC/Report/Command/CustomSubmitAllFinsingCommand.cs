using Autofac;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Command
{
    public class CustomSubmitAllFinsingCommand : WorkflowStateCommandBase
    {
        public CustomSubmitAllFinsingCommand(IComponentContext container) : base(container)
        {
        }

        #region Methods

        public override async Task<bool> AllowedCommand()
        {
            var uaucReport = UnitOfWork.UAUCReportRepository.GetById(RecordId);

            if (uaucReport != null)
            {
                var anySubmittedActionItems = await UnitOfWork.ActionItemRepository.GetQuery(t =>
                    t.UAUCReportId == uaucReport.Id &&
                    t.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft).AnyAsync();

                var anyActionItems = await UnitOfWork.ActionItemRepository.GetQuery(t =>
                    t.UAUCReportId == uaucReport.Id).AnyAsync();
                return !uaucReport.HasSubmittedAllFindings && !anySubmittedActionItems && anyActionItems;
            }

            return true;
        }

        #endregion
    }
}
