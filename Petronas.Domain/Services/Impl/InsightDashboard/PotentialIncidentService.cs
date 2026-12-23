using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class PotentialIncidentService : BaseService, IPotentialIncidentService
    {
        public PotentialIncidentService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PotentialIncidentLineChartViewModel> GetLineChartAsync(GetPotentialIncidentLineChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentLineChartCommand, PotentialIncidentLineChartViewModel>(command);
        }

        public Task<PaginatedResult<PotentialIncidentItemViewModel>> SearchAsync(SearchPotentialIncidentCommand command)
        {
            return commandProcessor.ProcessAsync<SearchPotentialIncidentCommand, PaginatedResult<PotentialIncidentItemViewModel>>(command);
        }

        public Task<HazardPotentialIncidentViewModel> GetHazardAsync(GetPotentialIncidentHazardCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentHazardCommand, HazardPotentialIncidentViewModel>(command);
        }

        public Task<List<CategoryTablePotentialIncidentViewModel>> GetCategoryTablesAsync(GetPotentialIncidentCategoryTablesCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentCategoryTablesCommand, List<CategoryTablePotentialIncidentViewModel>>(command);
        }

        public Task<PISubCategoryLineChartViewModel> GetSubCategoryLineChartAsync(GetPISubCategoryLineChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetPISubCategoryLineChartCommand, PISubCategoryLineChartViewModel>(command);
        }

        public Task<PotentialIncidentPieChartViewModel> GetPotentialIncidentFireExplosionPieChartAsync(GetPotentialIncidentFireExplosionPieChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentFireExplosionPieChartCommand, PotentialIncidentPieChartViewModel>(command);
        }

        public Task<PotentialIncidentPieChartViewModel> GetPotentialIncidentLopcPieChartAsync(GetPotentialIncidentLopcPieChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentLopcPieChartCommand, PotentialIncidentPieChartViewModel>(command);
        }

        public Task<PotentialIncidentExportExcelViewModel> ExportExcelAsync(PotentialIncidentExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<PotentialIncidentExportExcelCommand, PotentialIncidentExportExcelViewModel>(command);
        }
    }
}
