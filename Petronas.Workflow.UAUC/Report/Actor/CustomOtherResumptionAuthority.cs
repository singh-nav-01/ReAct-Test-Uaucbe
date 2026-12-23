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
    public class CustomOtherResumptionAuthority : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomOtherResumptionAuthority(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var otherEndorsers = UnitOfWork.UAUCReportOtherResumptionAuthorityRepository
                .GetQuery(x => x.UAUCReportId == WorkflowExecutionParam.RecordId).Select(x => x.UserId);
            return await otherEndorsers.ToListAsync();
        }
    }
}
