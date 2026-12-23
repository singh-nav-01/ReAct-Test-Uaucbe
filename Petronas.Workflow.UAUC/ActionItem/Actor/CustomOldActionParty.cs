using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Actor
{
    public class CustomOldActionParty : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomOldActionParty(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Old Action Party ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            return await UnitOfWork.ActionItemRepository.GetQuery(t => t.Id == RecordId).Select(t => t.ActionPartyId.Value)
                .ToListAsync();
        }
    }
}
