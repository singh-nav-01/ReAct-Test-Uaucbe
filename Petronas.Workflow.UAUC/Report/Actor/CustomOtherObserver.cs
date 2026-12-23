using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Actor
{
    public class CustomOtherObserver : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomOtherObserver(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var otherObservers = UnitOfWork.UAUCReportOtherObserverRepository
                .GetQuery(x => x.UAUCReportId == WorkflowExecutionParam.RecordId && x.IsRegisterUser).Select(x => x.UserId.Value);
            return otherObservers.ToList();
        }
    }
}
