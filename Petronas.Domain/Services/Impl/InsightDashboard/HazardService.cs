using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.InsightDashboard;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public class HazardService : BaseService, IHazardService
    {
        public HazardService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<List<HazardTabViewModel>> GetTabAsync(GetHazardTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardTabCommand, List<HazardTabViewModel>>(command);
        }

        public Task<HazardByTypeViewModel> GetHazardByTypeAsync(GetHazardByTypeCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardByTypeCommand, HazardByTypeViewModel>(command);
        }

        public Task<PaginatedResult<HazardItemViewModel>> SearchAsync(SearchHazardCommand command)
        {
            return commandProcessor.ProcessAsync<SearchHazardCommand, PaginatedResult<HazardItemViewModel>>(command);
        }

        public Task<HazardExportExcelViewModel> ExportExcelAsync(HazardExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<HazardExportExcelCommand, HazardExportExcelViewModel>(command);
        }

        public Task<List<HazardParentChecklistTab>> GetHazardParentChecklistTabAsync(GetHazardParentChecklistTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardParentChecklistTabCommand, List<HazardParentChecklistTab>>(command);
        }

        public Task<HazardLineChartViewModel> GetHazardLineChartAsync(GetHazardLineChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardLineChartCommand, HazardLineChartViewModel>(command);
        }

        public Task<List<HazardCategoryTableViewModel>> GetHazardCategoryTablesAsync(GetHazardCategoryTablesCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardCategoryTablesCommand, List<HazardCategoryTableViewModel>>(command);
        }

        public Task<GetHazardPotentialIncidentViewModel> GetHazardPotentialIncidentAsync(GetHazardPotentialIncidentCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardPotentialIncidentCommand, GetHazardPotentialIncidentViewModel>(command);
        }

        public Task<HazardTrendSpikeColumnChartViewModel> GetTrendSpikeColumnChartAsync(GetHazardTrendSpikeColumnChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardTrendSpikeColumnChartCommand, HazardTrendSpikeColumnChartViewModel>(command);
        }

        public Task<HazardRiskCalculationViewModel> GetHazardRiskCalculationAsync(GetHazardRiskCalculationCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardRiskCalculationCommand, HazardRiskCalculationViewModel>(command);
        }

        public Task<ExportExcelHazardMultipleTabViewModel> ExportExcelHazardMultipleTabAsync(ExportExcelHazardMultipleTabCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelHazardMultipleTabCommand, ExportExcelHazardMultipleTabViewModel>(command);
        }

        public Task<HazardSubCategoryByTypeViewModel> GetHazardSubCategoryByTypeAsync(GetHazardSubCategoryByTypeCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardSubCategoryByTypeCommand, HazardSubCategoryByTypeViewModel>(command);
        }

        public Task<HazardSubCategoryLineChartViewModel> GetHazardSubCategoryLineChartAsync(GetHazardSubCategoryLineChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardSubCategoryLineChartCommand, HazardSubCategoryLineChartViewModel>(command);
        }

        public Task<List<HazardSubCategoryTableViewModel>> GetHazardSubCategoryTablesAsync(GetHazardSubCategoryTablesCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardSubCategoryTablesCommand, List<HazardSubCategoryTableViewModel>>(command);
        }

        public Task<GetHazardPotentialIncidentSubCategoryViewModel> GetHazardPotentialIncidentSubCategoryAsync(GetHazardPotentialIncidentSubCategoryCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardPotentialIncidentSubCategoryCommand, GetHazardPotentialIncidentSubCategoryViewModel>(command);
        }

        public Task<List<HazardChecklistTabViewModel>> GetHazardChecklistTabAsync(GetHazardChecklistTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetHazardChecklistTabCommand, List<HazardChecklistTabViewModel>>(command);
        }
    }
}
