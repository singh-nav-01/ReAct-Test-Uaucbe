using Autofac;
using log4net;
using System;

namespace Petronas.Workflow.UAUC.ActionItem.State
{
    public class CustomImplementationStateActionSubmitted : ActionItemCustomStateBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomImplementationStateActionSubmitted(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom State ");
        }

        public override async System.Threading.Tasks.Task PostStateExecutionAsync()
        {
            var entity = await UnitOfWork.ActionItemRepository.GetByIdAsync(WorkflowExecutionParam.RecordId);
            if (entity != null)
            {
                if (entity.RevisedDueDate.HasValue)
                {
                    entity.DueDate = entity.RevisedDueDate.GetValueOrDefault();
                    entity.RevisedDueDate = null;
                }

                if (entity.SubmittedBy == null)
                {
                    entity.SubmittedBy = SignInManager.CurrentUserId;
                    entity.SubmittedDate = DateTime.Now.ToUniversalTime();
                    entity.RevisedDueDate = DateTime.Now;
                }

            }
        }

    }
}
