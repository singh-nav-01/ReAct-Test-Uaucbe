using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Domain.ViewModel.StatisticDashboard;
using Petronas.Domain.ViewModel.UAUC;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.StatisticDashboard
{
    public interface IStatisticDashboardService
    {
        Task<UAUCSOColumnChartByStatusViewModel> GetColumnChartAsync(GetUAUCSOColumnChartByStatusCommand command);
        Task<List<UAUCSODonutChartByStatusViewModel>> GetDonutChartAsync(GetUAUCSODonutChartByStatusCommand command);

        Task<UAUCSOColumnChartbyCheckListViewModel> GetUAUCSOColumnChartbyCheckList(GetUAUCSOColumnChartbyCheckListCommand command);

        Task<UAUCTotalObservationViewModel> GetUAUCTotalObservation(GetUAUCTotalObservationCommand command);

        Task<HighestDepartmentReporterViewModel> GetHighestDepartmentReporter(GetHighestDepartmentReporterCommand command);

        Task<List<HighestReporterViewModel>> GetHighestReporter(GetHighestReporterCommand command);

        Task<ExportSoByCheckListViewModel> ExportSoByCheckListAsync(ExportToExcelCLCommand command);

        Task<List<HighestReporterRemoteWorkViewModel>> GetHighestReporterRemoteWork(GetHighestReporterRemoteWorkCommand command);

        Task<HighestDepartmentReporterRemoteWorkViewModel> GetHighestDepartmentReporterRemoteWork(GetHighestDepartmentReporterRemoteWorkCommand command);
        Task<PaginatedResult<ActionItemViewModel>> GetActionItemByStatus(GetListActionItemDoughnutCommand request);
        Task<Dictionary<string, string>> GetFilterConditions(GetListActionItemDoughnutCommand request);
        Task<ExportUaucReportStreamViewModel> ExportActionItemByStatus(GetListActionItemDoughnutCommand request);
    }
}
