using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Actor
{
    public class CustomResumptionAuthorityAndOther : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomResumptionAuthorityAndOther(IComponentContext context) : base(context)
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
            if (uaucReport != null && uaucReport.ResumptionAuthorityId.HasValue)
            {
                userIds.Add(uaucReport.ResumptionAuthorityId.Value);
            }

            var otherResumptionAuthorities = UnitOfWork.UAUCReportOtherResumptionAuthorityRepository
               .GetQuery(x => x.UAUCReportId == uaucReportId).Select(x => x.UserId);
            if (otherResumptionAuthorities.Any())
            {
                userIds.AddRange(otherResumptionAuthorities);
            }
            return userIds;
        }
    }
}
