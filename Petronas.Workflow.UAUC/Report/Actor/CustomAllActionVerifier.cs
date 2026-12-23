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
    public class CustomAllActionVerifier : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomAllActionVerifier(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var userIds = await UnitOfWork.ActionItemRepository
                .GetQuery(x => x.UAUCReportId == WorkflowExecutionParam.RecordId).Where(t => t.ActionVerifierId.HasValue)
                .Select(x => x.ActionVerifierId.Value).ToListAsync();
            userIds.AddRange(await UnitOfWork.ActionItemRepository
                .GetQuery(x => x.UAUCReportId == WorkflowExecutionParam.RecordId)
                .SelectMany(t => t.ActionVerifiers).Where(t => t.UserId.HasValue).Select(t => t.UserId.Value).ToListAsync());
            return userIds;
        }
    }
}