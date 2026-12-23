using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;

namespace Petronas.Workflow.UAUC.Report.State
{
    public class CustomImplementationStateReportRejected : WorkflowStateBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomImplementationStateReportRejected(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom State ");
        }

        public override void PostStateExecution()
        {
            var entity = UnitOfWork.UAUCReportRepository.GetById(WorkflowExecutionParam.RecordId);
            if (entity != null)
            {
                if (!entity.RejectedById.HasValue)
                {
                    entity.RejectedById = SignInManager.CurrentUserId;
                }

                if (entity.RejectedDate == null)
                {
                    entity.RejectedDate = DateTime.Now;
                }

                if (string.IsNullOrEmpty(entity.ReasonForRejection))
                {
                    entity.ReasonForRejection = WorkflowExecutionParam.UserRemark;
                }

                UnitOfWork.UAUCReportRepository.Update(entity);
            }
        }
    }
}
