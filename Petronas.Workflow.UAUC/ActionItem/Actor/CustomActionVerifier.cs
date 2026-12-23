using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Actor
{
    public class CustomActionVerifier : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomActionVerifier(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var actionVerifiers = UnitOfWork.ActionVerifierRepository
                .GetQuery(x => x.ActionItemId == WorkflowExecutionParam.RecordId && x.UserId.HasValue).Select(x => x.UserId.Value);
            return actionVerifiers.ToList();

        }
    }
}
