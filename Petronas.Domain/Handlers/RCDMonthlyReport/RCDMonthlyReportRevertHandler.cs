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
using Petronas.Workflow.Core.Base;
using Petronas.Workflow.Core.Model;

namespace Petronas.Domain.Handlers.RCDMonthlyReport
{
    public class RCDMonthlyReportRevertHandler : BaseHandler, ICommandHandler<RCDMonthlyReportRevertCommand, bool>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public RCDMonthlyReportRevertHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public bool Execute(RCDMonthlyReportRevertCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RCDMonthlyReportRevertCommand request)
        {
            if (request.Data.Count > 0)
            {
                await UpdateFacilityWorkflows(request);

                await UpdateRCDWorkflow(request);

                await unitOfWork.SaveChangesAsync();

                return true;
            }

            return false;
        }

        private async Task UpdateFacilityWorkflows(RCDMonthlyReportRevertCommand request)
        {
            var facilityReportIds = request.Data.Select(t => t.Id).ToList();
            var allFacilityReports = await unitOfWork.FacilityMonthlyReportRepository.GetQuery()
                .Where(t => facilityReportIds.Contains(t.Id)).ToListAsync();

            foreach (var entity in allFacilityReports)
            {
                var item = request.Data.FirstOrDefault(t => t.Id == entity.Id);

                if (item.SelectedHSE)
                {
                    var wfBase = new WorkflowConfigurationBase(_componentContext);
                    await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.HSEFacilityReport,
                        Constant.Performance.PerformanceReportStatus.Reverted, entity.Id, new WorkflowExecutionParam
                        {
                            RecordId = entity.Id,
                            ReferenceNo = entity.ReportNo,
                            UpdatingData = entity,
                        });
                }

                if (item.SelectedPSM)
                {
                    var wfBase = new WorkflowConfigurationBase(_componentContext);
                    await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.PSMFacilityReport,
                        Constant.Performance.PerformanceReportStatus.Reverted, entity.Id, new WorkflowExecutionParam
                        {
                            RecordId = entity.Id,
                            ReferenceNo = entity.ReportNo,
                            UpdatingData = entity,
                        });

                }

                entity.Status = item.SelectedHSE && item.SelectedPSM ? Constant.Performance.PerformanceReportStatus.Reverted
                    : Constant.Performance.PerformanceReportStatus.Open;
            }
        }

        private async Task UpdateRCDWorkflow(RCDMonthlyReportRevertCommand request)
        {
            var rcdReport = await unitOfWork.RCDMonthlyReportRepository.GetByIdAsync(request.RCDId);

            if (request.Data.Any(t => t.SelectedHSE))
            {
                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.HSETabRCDReport,
                    Constant.Performance.PerformanceReportStatus.Reverted, rcdReport.Id, new WorkflowExecutionParam
                    {
                        RecordId = rcdReport.Id,
                        ReferenceNo = rcdReport.ReportNo,
                        UpdatingData = rcdReport,
                    });
            }

            if (request.Data.Any(t => t.SelectedPSM))
            {
                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.PSMTabRCDReport,
                    Constant.Performance.PerformanceReportStatus.Reverted, rcdReport.Id, new WorkflowExecutionParam
                    {
                        RecordId = rcdReport.Id,
                        ReferenceNo = rcdReport.ReportNo,
                        UpdatingData = rcdReport,
                    });
            }

            var wfRCD = new WorkflowConfigurationBase(_componentContext);
            await wfRCD.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.RCDReport,
                Constant.Performance.PerformanceReportStatus.Open, rcdReport.Id, new WorkflowExecutionParam
                {
                    RecordId = rcdReport.Id,
                    ReferenceNo = rcdReport.ReportNo,
                    UpdatingData = rcdReport,
                });

            rcdReport.Status = Constant.Performance.PerformanceReportStatus.Open;
        }
    }
}