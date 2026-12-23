using Autofac;
using log4net;
using Petronas.Workflow.Base;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Finding.Parameter
{
    public class CustomParam : WorkflowParamBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomParam(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Param ");
        }

        public override async Task<object> DataModel()
        {
            ilog.Info("Init param model ");
            var uaucReportId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId").ToString());
            var uaucReport = UnitOfWork.UAUCReportRepository
                .GetQuery()
                .FirstOrDefault(c => c.Id == uaucReportId);
            var model = new
            {
                EndorserUserId = uaucReport != null ? Convert.ToString(uaucReport.EndorserUserId) : string.Empty,
                FindingId = !string.IsNullOrEmpty(Convert.ToString(WorkflowExecutionParam.RecordId))
                    ? Convert.ToString(WorkflowExecutionParam.RecordId)
                    : string.Empty,
                UAUCReportId = GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId").ToString()
                    : string.Empty
            };
            return model;
        }


    }
}
