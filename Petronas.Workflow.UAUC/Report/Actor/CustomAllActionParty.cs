using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Actor
{
    public class CustomAllActionParty : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomAllActionParty(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var actionPartyIds = await UnitOfWork.ActionItemRepository
                .GetQuery(x => x.UAUCReportId == WorkflowExecutionParam.RecordId).Where(t => t.ActionPartyId.HasValue)
                .Select(x => x.ActionPartyId.Value).ToListAsync();
            actionPartyIds.AddRange(await UnitOfWork.ActionItemRepository
                .GetQuery(x => x.UAUCReportId == WorkflowExecutionParam.RecordId)
                .SelectMany(t => t.ActionItemOtherActionParties).Select(t => t.UserId).ToListAsync());
            return actionPartyIds;
        }
    }
}
