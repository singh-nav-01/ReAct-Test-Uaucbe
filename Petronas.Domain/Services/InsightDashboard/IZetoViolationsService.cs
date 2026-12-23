using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.InsightDashboard
{
    public interface IZetoViolationsService
    {
        Task<List<ZetoTabViewModel>> GetTabAsync(GetZetoTabCommand command);
        Task<PaginatedResult<ZetoItemViewModel>> SearchAsync(SearchZetoCommand command);
        Task<List<ZetoTabByCategoryViewModel>> GetTabByCategoryAsync(GetZetoTabByCategoryCommand command);
        Task<ZetoLineChartViewModel> GetLineChartAsync(GetZetoLineChartCommand command);
        Task<List<ZetoCategoryTablesViewModel>> GetCategoryTablesAsync(GetZetoCategoryTablesCommand command);
        Task<ZetoPotentialIncidentViewModel> GetPotentialIncidentAsync(GetZetoPotentialIncidentCommand command);
        Task<ExportExcelZetoViewModel> ExportExcelAsync(ExportExcelZetoCommand command);
        Task<ExportExcelZetoMultipleTabViewModel> ExportExcelMultipleTabAsync(ExportExcelZetoMultipleTabCommand command);
    }
}
