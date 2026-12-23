using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.InsightDashboard
{
    public interface IQualityCheckingService
    {
        Task<List<QualityCheckingChartViewModel>> GetDonutChartAsync(GetQualityCheckingDonutChartCommand command);
        Task<PaginatedResult<QualityCheckingItemViewModel>> SearchAsync(SearchQualityCheckingCommand command);
        Task<QualityCheckingExportExcelViewModel> ExportExcelAsync(QualityCheckingExportExcelCommand command);
    }
}
