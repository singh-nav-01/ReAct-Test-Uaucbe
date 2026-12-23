using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Control
{
    public class CustomAddNewFindingControl : WorkflowControlBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomAddNewFindingControl(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Command ");
        }

        public override async Task<bool> IsAllowed()
        {
            bool isAllowed = await base.IsAllowed();
            var uaucReport = UnitOfWork.UAUCReportRepository.GetQuery()
           .Where(t => t.Id == WorkflowExecutionParam.RecordId)
           .FirstOrDefault();
            if (uaucReport != null && uaucReport.HasSubmittedAllFindings)
            {
                isAllowed = false;
            }
            return isAllowed;
        }

    }
}
