using Autofac;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Command
{
    public class CustomAddMoreCommand : WorkflowStateCommandBase
    {
        public CustomAddMoreCommand(IComponentContext container) : base(container)
        {
        }

        public override async Task<bool> AllowedCommand()
        {
            var query = UnitOfWork.ActionItemRepository.GetQuery(t => t.UAUCReportId == RecordId);
            return await query.AnyAsync() && !await query
                .Where(t => t.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft).AnyAsync();
        }
    }
}
