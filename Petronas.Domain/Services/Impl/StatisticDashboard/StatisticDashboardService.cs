using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Services.StatisticDashboard;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Domain.ViewModel.StatisticDashboard;
using Petronas.Domain.ViewModel.UAUC;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.StatisticDashboard
{
    public class StatisticDashboardService : BaseService, IStatisticDashboardService
    {
        private readonly IPetronasUnitOfWork _unitOfWork;
        public StatisticDashboardService(ICommandProcessor commandProcessor, IPetronasUnitOfWork unitOfWork) : base(commandProcessor)
        {
            this._unitOfWork = unitOfWork;
        }

        public Task<UAUCSOColumnChartByStatusViewModel> GetColumnChartAsync(GetUAUCSOColumnChartByStatusCommand command)
        {
            return commandProcessor
                .ProcessAsync<GetUAUCSOColumnChartByStatusCommand, UAUCSOColumnChartByStatusViewModel>(command);
        }

        public Task<List<UAUCSODonutChartByStatusViewModel>> GetDonutChartAsync(GetUAUCSODonutChartByStatusCommand command)
        {
            return commandProcessor
                .ProcessAsync<GetUAUCSODonutChartByStatusCommand, List<UAUCSODonutChartByStatusViewModel>>(command);
        }

        public Task<UAUCSOColumnChartbyCheckListViewModel> GetUAUCSOColumnChartbyCheckList(GetUAUCSOColumnChartbyCheckListCommand command)
        {
            return commandProcessor
                .ProcessAsync<GetUAUCSOColumnChartbyCheckListCommand, UAUCSOColumnChartbyCheckListViewModel>(command);
        }

        public Task<UAUCTotalObservationViewModel> GetUAUCTotalObservation(GetUAUCTotalObservationCommand command)
        {
            return commandProcessor
                .ProcessAsync<GetUAUCTotalObservationCommand, UAUCTotalObservationViewModel>(command);
        }

        public Task<HighestDepartmentReporterViewModel> GetHighestDepartmentReporter(GetHighestDepartmentReporterCommand command)
        {
            return commandProcessor
                .ProcessAsync<GetHighestDepartmentReporterCommand, HighestDepartmentReporterViewModel>(command);
        }

        public Task<List<HighestReporterViewModel>> GetHighestReporter(GetHighestReporterCommand command)
        {
            return commandProcessor.ProcessAsync<GetHighestReporterCommand, List<HighestReporterViewModel>>(command);
        }

        public Task<ExportSoByCheckListViewModel> ExportSoByCheckListAsync(ExportToExcelCLCommand request)
        {
            return commandProcessor.ProcessAsync<ExportToExcelCLCommand, ExportSoByCheckListViewModel>(request);
        }

        public Task<List<HighestReporterRemoteWorkViewModel>> GetHighestReporterRemoteWork(GetHighestReporterRemoteWorkCommand request)
        {
            return commandProcessor.ProcessAsync<GetHighestReporterRemoteWorkCommand, List<HighestReporterRemoteWorkViewModel>>(request);
        }

        public Task<HighestDepartmentReporterRemoteWorkViewModel> GetHighestDepartmentReporterRemoteWork(GetHighestDepartmentReporterRemoteWorkCommand request)
        {
            return commandProcessor.ProcessAsync<GetHighestDepartmentReporterRemoteWorkCommand, HighestDepartmentReporterRemoteWorkViewModel>(request);
        }

        public Task<PaginatedResult<ActionItemViewModel>> GetActionItemByStatus(GetListActionItemDoughnutCommand request)
        {
            return commandProcessor.ProcessAsync<GetListActionItemDoughnutCommand, PaginatedResult<ActionItemViewModel>>(request);
        }

        public Task<ExportUaucReportStreamViewModel> ExportActionItemByStatus(GetListActionItemDoughnutCommand request)
        {
            return commandProcessor.ProcessAsync<GetListActionItemDoughnutCommand, ExportUaucReportStreamViewModel>(request);
        }

        public async Task<Dictionary<string, string>> GetFilterConditions(GetListActionItemDoughnutCommand request)
        {
            var result = new Dictionary<string, string>
            {
                { "From Date", request.StartDate.HasValue ? request.StartDate.Value.ToString(Constant.DateFormatExcel) : string.Empty },
                { "To Date", request.EndDate.HasValue ? request.EndDate.Value.ToString(Constant.DateFormatExcel) : string.Empty }
            };
            string organizationName = null;
            if (request.OrganizationId != null)
                organizationName = await _unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == request.OrganizationId).Select(t => t.Name).FirstOrDefaultAsync();
            result.Add("Organization", organizationName);

            string locationName = null;
            if (request.LocationId != null)
                locationName = await _unitOfWork.MDLocationRepository.GetQuery(t => t.Id == request.LocationId).Select(t => t.Name).FirstOrDefaultAsync();
            result.Add("Location", locationName);

            string oracleCompanyName = null;
            if (!string.IsNullOrEmpty(request.CompanyOid))
                oracleCompanyName = await _unitOfWork.OracleCompanyRepository.GetQuery(t => t.Oid == request.CompanyOid).Select(t => t.Name).FirstOrDefaultAsync();
            result.Add("Company", oracleCompanyName);

            string subDepartmentName = null;
            if (request.SubDepartmentId != null)
                subDepartmentName = await _unitOfWork.MDLocationRepository.GetQuery(t => t.Id == request.SubDepartmentId).Select(t => t.Name).FirstOrDefaultAsync();
            result.Add("Sub Department", subDepartmentName);

            return result;
        }
    }
}
