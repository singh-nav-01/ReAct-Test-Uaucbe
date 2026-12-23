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
    public class CustomEndorserAndOtherEndorser : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomEndorserAndOtherEndorser(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var userIds = new List<Guid>();

            var uaucReportId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId").ToString());
            var uaucReport = UnitOfWork.UAUCReportRepository
                .GetQuery()
                .FirstOrDefault(c => c.Id == uaucReportId);
            if (uaucReport != null && uaucReport.EndorserUserId.HasValue)
            {
                userIds.Add(uaucReport.EndorserUserId.Value);
            }

            var otherEndorsers = await UnitOfWork.UAUCReportOtherEndorserRepository
                .GetQuery(x => x.UAUCReportId == uaucReportId).Select(x => x.UserId).ToListAsync();
            if (otherEndorsers.Any())
            {
                userIds.AddRange(otherEndorsers);
            }

            return userIds;
        }
    }
}
