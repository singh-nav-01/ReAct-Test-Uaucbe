using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.InsightDashboard
{
    public interface IHazardService
    {
        Task<List<HazardTabViewModel>> GetTabAsync(GetHazardTabCommand command);
        Task<HazardByTypeViewModel> GetHazardByTypeAsync(GetHazardByTypeCommand command);
        Task<PaginatedResult<HazardItemViewModel>> SearchAsync(SearchHazardCommand command);
        Task<HazardExportExcelViewModel> ExportExcelAsync(HazardExportExcelCommand command);
        Task<List<HazardParentChecklistTab>> GetHazardParentChecklistTabAsync(GetHazardParentChecklistTabCommand command);
        Task<HazardLineChartViewModel> GetHazardLineChartAsync(GetHazardLineChartCommand command);
        Task<List<HazardCategoryTableViewModel>> GetHazardCategoryTablesAsync(GetHazardCategoryTablesCommand command);
        Task<GetHazardPotentialIncidentViewModel> GetHazardPotentialIncidentAsync(GetHazardPotentialIncidentCommand command);
        Task<HazardTrendSpikeColumnChartViewModel> GetTrendSpikeColumnChartAsync(GetHazardTrendSpikeColumnChartCommand command);
        Task<HazardRiskCalculationViewModel> GetHazardRiskCalculationAsync(GetHazardRiskCalculationCommand command);
        Task<ExportExcelHazardMultipleTabViewModel> ExportExcelHazardMultipleTabAsync(ExportExcelHazardMultipleTabCommand command);
        Task<HazardSubCategoryByTypeViewModel> GetHazardSubCategoryByTypeAsync(GetHazardSubCategoryByTypeCommand command);
        Task<HazardSubCategoryLineChartViewModel> GetHazardSubCategoryLineChartAsync(GetHazardSubCategoryLineChartCommand command);
        Task<List<HazardSubCategoryTableViewModel>> GetHazardSubCategoryTablesAsync(GetHazardSubCategoryTablesCommand command);
        Task<GetHazardPotentialIncidentSubCategoryViewModel> GetHazardPotentialIncidentSubCategoryAsync(GetHazardPotentialIncidentSubCategoryCommand command);
        Task<List<HazardChecklistTabViewModel>> GetHazardChecklistTabAsync(GetHazardChecklistTabCommand command);
    }
}
