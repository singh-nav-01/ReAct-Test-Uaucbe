using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.InsightDashboard
{
    public interface IPotentialIncidentByLevelService
    {
        Task<PotentialIncidentByLevelColumnChartViewModel> GetColumnChart(GetPotentialIncidentByLevelColumnChartCommand command);
        Task<PotentialIncidentByLevelDonutChartViewModel> GetDonutChartAsync(GetPotentialIncidentByLevelDonutChartCommand command);
        Task<List<PotentialIncidentByLevelTabViewModel>> GetTabAsync(GetPotentialIncidentByLevelTabCommand command);
        Task<PaginatedResult<PotentialIncidentItemByLevelViewModel>> SearchAsync(SearchPotentialIncidentByLevelCommand command);

        Task<PotentialIncidentByLevelExportExcelViewModel> ExportExcelAsync(PotentialIncidentByLevelExportExcelCommand command);
        Task<ExportExcelPotentialIncidentByLevelMultipleTabViewModel> ExportExcelMultipleTabAsync(ExportExcelPotentialIncidentByLevelMultipleTabCommand command);
    }
}
