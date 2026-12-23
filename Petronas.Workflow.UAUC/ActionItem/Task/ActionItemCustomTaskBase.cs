using Autofac;
using Petronas.Workflow.Base;
using System;

namespace Petronas.Workflow.UAUC.ActionItem.Task
{
    public class ActionItemCustomTaskBase : WorkflowTaskBase
    {
        public ActionItemCustomTaskBase(IComponentContext context) : base(context)
        {
        }

        protected Petronas.Model.Entities.UAUCReport GetUaucReport(Guid uaucReportId)
        {
            return UnitOfWork.UAUCReportRepository.GetById(uaucReportId);
        }

        protected Petronas.Model.Entities.Finding GetFinding(Guid findingId)
        {
            return UnitOfWork.FindingRepository.GetById(findingId);
        }

        protected Petronas.Model.Entities.ActionItem GetActionItem(Guid actionId)
        {
            return UnitOfWork.ActionItemRepository.GetById(actionId);
        }
    }
}
