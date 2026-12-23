using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IPotentialIncidentService
    {
        Task<PotentialIncidentLineChartViewModel> GetLineChartAsync(GetPotentialIncidentLineChartCommand command);
        Task<PaginatedResult<PotentialIncidentItemViewModel>> SearchAsync(SearchPotentialIncidentCommand command);
        Task<HazardPotentialIncidentViewModel> GetHazardAsync(GetPotentialIncidentHazardCommand command);
        Task<List<CategoryTablePotentialIncidentViewModel>> GetCategoryTablesAsync(GetPotentialIncidentCategoryTablesCommand command);

        Task<PISubCategoryLineChartViewModel> GetSubCategoryLineChartAsync(GetPISubCategoryLineChartCommand command);
        Task<PotentialIncidentPieChartViewModel> GetPotentialIncidentFireExplosionPieChartAsync(GetPotentialIncidentFireExplosionPieChartCommand command);
        Task<PotentialIncidentPieChartViewModel> GetPotentialIncidentLopcPieChartAsync(GetPotentialIncidentLopcPieChartCommand command);
        Task<PotentialIncidentExportExcelViewModel> ExportExcelAsync(PotentialIncidentExportExcelCommand command);
    }
}
