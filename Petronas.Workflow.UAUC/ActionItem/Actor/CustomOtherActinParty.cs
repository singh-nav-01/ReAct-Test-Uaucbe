using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Actor
{
    public class CustomOtherActinParty : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomOtherActinParty(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var otherActionParties = UnitOfWork.ActionItemOtherActionPartyRepository
                .GetQuery(x => x.ActionItemId == WorkflowExecutionParam.RecordId).Select(x => x.UserId);
            return otherActionParties.ToList();
        }
    }
}
