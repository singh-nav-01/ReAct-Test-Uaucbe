using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.CentralMonthlyReport;
using Petronas.Domain.ViewModel.CentralMonthlyReport;
using Petronas.Workflow.Core.Base;
using Petronas.Workflow.Core.Model;
using System.Collections.Generic;

namespace Petronas.Domain.Handlers.CentralMonthlyReport
{
    public class RevertListRcdMonthlyReportHandler : BaseHandler, ICommandHandler<RevertListRcdlMonthlyReportCommand, bool>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public RevertListRcdMonthlyReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public bool Execute(RevertListRcdlMonthlyReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RevertListRcdlMonthlyReportCommand request)
        {
            var rcdReportIds = request.RcdMonthlyReportRevertItems.Select(x => x.Id).ToList();

            var rcdReports = await unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(x=> rcdReportIds.Contains(x.Id)).ToListAsync();

            foreach (var item in request.RcdMonthlyReportRevertItems)
            {
                var rcdReport = rcdReports.FirstOrDefault(x => x.Id == item.Id);
                if(rcdReport == null)
                    continue;

                //Revert Record
                await RevertRcdMonthlyReportById(rcdReport, item);
            }

            return await unitOfWork.SaveChangesAsync() >0;
        }

        private async Task RevertRcdMonthlyReportById(Model.Entities.RCDMonthlyReport rcdReport, RcdMonthlyReportRevertItemViewModel item)
        {
            var isOpuWithoutFacilityRecord = await unitOfWork.WorkflowInstanceRepository.GetQuery()
                .AnyAsync(t => t.RecordId == rcdReport.Id
                && t.WorkflowState.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.OPUReportWithoutFacility);

            List<string> workflowRCDNames = new List<string>
            {
                WorkflowConfigurationConstant.WorkflowName.HSETabOPUReportWithoutFacility,
                WorkflowConfigurationConstant.WorkflowName.PSMTabOPUReportWithoutFacility,
                WorkflowConfigurationConstant.WorkflowName.OPUReportWithoutFacility
            };
            
            if (!isOpuWithoutFacilityRecord)
            {
                workflowRCDNames = new System.Collections.Generic.List<string>
                {
                    WorkflowConfigurationConstant.WorkflowName.HSETabRCDReport,
                    WorkflowConfigurationConstant.WorkflowName.PSMTabRCDReport,
                    WorkflowConfigurationConstant.WorkflowName.RCDReport
                };
            }

            //Revert HseTab
            var wfHseTab = new WorkflowConfigurationBase(_componentContext);
            await wfHseTab.StateInvokedManually(workflowRCDNames[0],
                Constant.Performance.PerformanceReportStatus.Reverted, rcdReport.Id, new WorkflowExecutionParam
                {
                    RecordId = rcdReport.Id,
                    ReferenceNo = rcdReport.ReportNo,
                    UpdatingData = rcdReport,
                    UserRemark = item.Remark
                });

            //Revert PsmTab
            var wfPsmTab = new WorkflowConfigurationBase(_componentContext);
            await wfPsmTab.StateInvokedManually(workflowRCDNames[1],
                Constant.Performance.PerformanceReportStatus.Reverted, rcdReport.Id, new WorkflowExecutionParam
                {
                    RecordId = rcdReport.Id,
                    ReferenceNo = rcdReport.ReportNo,
                    UpdatingData = rcdReport,
                    UserRemark = item.Remark
                });

            //Revert Rcd Report
            var wfRcdReport = new WorkflowConfigurationBase(_componentContext);
            await wfRcdReport.StateInvokedManually(workflowRCDNames[2],
                Constant.Performance.PerformanceReportStatus.Open, rcdReport.Id, new WorkflowExecutionParam
                {
                    RecordId = rcdReport.Id,
                    ReferenceNo = rcdReport.ReportNo,
                    UpdatingData = rcdReport,
                    UserRemark = item.Remark
                });

            rcdReport.Status = Constant.Performance.PerformanceReportStatus.Open;
        }
    }
}
