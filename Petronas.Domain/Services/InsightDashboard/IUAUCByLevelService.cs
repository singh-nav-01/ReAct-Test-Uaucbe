using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IUAUCByLevelService
    {
        Task<UAUCByLevelColumnChartViewModel> GetColumnChartAsync(GetUAUCByLevelColumnChartCommand command);
        Task<UAUCByLevelDonutChartViewModel> GetDonutChartAsync(GetUAUCByLevelDonutChartCommand command);
        Task<List<UAUCByLevelTabViewModel>> GetTabAsync(GetUAUCByLevelTabCommand command);
        Task<PaginatedResult<UAUCByLevelItemViewModel>> SearchUAUCByLevelAsync(SearchUAUCByLevelCommand command);
        Task<UAUCByLevelExportExcelViewModel> ExportExcelAsync(UAUCByLevelExportExcelCommand command);
        Task<UAUCByLevelExportExcelActionItemViewModel> ExportExcelActionItemAsync(ExportExcelActionItemCommand command);
        Task<UAUCByLevelExportExcelMultipleTabViewModel> ExportExcelMultipleTabAsync(ExportExcelUAUCByLevelMultipleTabCommand command);
        Task<FileDownloadViewModel> ExportExcelActionItemMultipleTabAsync(ExportExcelActionItemMultipleTabCommand command);

        Task<PaginatedResult<ActionItemByReportViewModel>> SearchActionItemByReportAsync(SearchActionItemByReportCommand command);
    }
}
