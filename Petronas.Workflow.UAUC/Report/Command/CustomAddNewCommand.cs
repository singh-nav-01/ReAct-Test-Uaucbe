using Autofac;
using Petronas.Workflow.Base;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Command
{
    public class CustomAddNewCommand : WorkflowStateCommandBase
    {
        public CustomAddNewCommand(IComponentContext container) : base(container)
        {
        }

        public override async Task<bool> AllowedCommand()
        {
            return !await UnitOfWork.ActionItemRepository.GetQuery(t => t.UAUCReportId == RecordId).AnyAsync();
        }
    }
}
