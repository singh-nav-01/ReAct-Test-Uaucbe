using Autofac;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Command
{
    public class CustomApproveCommand : WorkflowStateCommandBase
    {
        public CustomApproveCommand(IComponentContext container) : base(container)
        {
        }

        public override async Task<string> GetNextCustomStateInternalName()
        {
            var entity = UnitOfWork.UAUCReportRepository.GetById(WorkflowExecutionParam.RecordId);
            if (entity.IsUnsafeCondition || entity.IsNearMiss)
                return Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved;
            return string.Empty;
        }

        public override async Task<string> PostCommandExecution()
        {
            var entity = UnitOfWork.UAUCReportRepository.GetById(WorkflowExecutionParam.RecordId);
            entity.ResumptionAuthorityDate = DateTime.Now;
            return string.Empty;
        }
    }
}
