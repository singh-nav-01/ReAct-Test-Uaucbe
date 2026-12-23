using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.InsightDashboard;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public class PotentialIncidentByLevelService : BaseService, IPotentialIncidentByLevelService
    {
        public PotentialIncidentByLevelService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PotentialIncidentByLevelColumnChartViewModel> GetColumnChart(GetPotentialIncidentByLevelColumnChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentByLevelColumnChartCommand, PotentialIncidentByLevelColumnChartViewModel>(command);
        }

        public Task<PotentialIncidentByLevelDonutChartViewModel> GetDonutChartAsync(GetPotentialIncidentByLevelDonutChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentByLevelDonutChartCommand, PotentialIncidentByLevelDonutChartViewModel>(command);
        }

        public Task<List<PotentialIncidentByLevelTabViewModel>> GetTabAsync(GetPotentialIncidentByLevelTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentByLevelTabCommand, List<PotentialIncidentByLevelTabViewModel>>(command);
        }

        public Task<PaginatedResult<PotentialIncidentItemByLevelViewModel>> SearchAsync(SearchPotentialIncidentByLevelCommand command)
        {
            return commandProcessor.ProcessAsync<SearchPotentialIncidentByLevelCommand, PaginatedResult<PotentialIncidentItemByLevelViewModel>>(command);
        }

        public Task<PotentialIncidentByLevelExportExcelViewModel> ExportExcelAsync(PotentialIncidentByLevelExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<PotentialIncidentByLevelExportExcelCommand, PotentialIncidentByLevelExportExcelViewModel>(command);
        }

        public Task<ExportExcelPotentialIncidentByLevelMultipleTabViewModel> ExportExcelMultipleTabAsync(ExportExcelPotentialIncidentByLevelMultipleTabCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelPotentialIncidentByLevelMultipleTabCommand, ExportExcelPotentialIncidentByLevelMultipleTabViewModel>(command);
        }
    }
}
