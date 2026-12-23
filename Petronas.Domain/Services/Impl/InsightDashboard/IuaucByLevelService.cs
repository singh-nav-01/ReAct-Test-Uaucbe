using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class IuaucByLevelService : BaseService, IUAUCByLevelService
    {
        public IuaucByLevelService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<UAUCByLevelColumnChartViewModel> GetColumnChartAsync(GetUAUCByLevelColumnChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetUAUCByLevelColumnChartCommand, UAUCByLevelColumnChartViewModel>(command);
        }

        public Task<UAUCByLevelDonutChartViewModel> GetDonutChartAsync(GetUAUCByLevelDonutChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetUAUCByLevelDonutChartCommand, UAUCByLevelDonutChartViewModel>(command);
        }

        public Task<List<UAUCByLevelTabViewModel>> GetTabAsync(GetUAUCByLevelTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetUAUCByLevelTabCommand, List<UAUCByLevelTabViewModel>>(command);
        }

        public Task<PaginatedResult<UAUCByLevelItemViewModel>> SearchUAUCByLevelAsync(SearchUAUCByLevelCommand command)
        {
            return commandProcessor.ProcessAsync<SearchUAUCByLevelCommand, PaginatedResult<UAUCByLevelItemViewModel>>(command);
        }

        public Task<UAUCByLevelExportExcelViewModel> ExportExcelAsync(UAUCByLevelExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<UAUCByLevelExportExcelCommand, UAUCByLevelExportExcelViewModel>(command);
        }

        public Task<PaginatedResult<ActionItemByReportViewModel>> SearchActionItemByReportAsync(SearchActionItemByReportCommand command)
        {
            return commandProcessor.ProcessAsync<SearchActionItemByReportCommand, PaginatedResult<ActionItemByReportViewModel>>(command);
        }

        public Task<UAUCByLevelExportExcelMultipleTabViewModel> ExportExcelMultipleTabAsync(ExportExcelUAUCByLevelMultipleTabCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelUAUCByLevelMultipleTabCommand, UAUCByLevelExportExcelMultipleTabViewModel>(command);
        }

        public Task<FileDownloadViewModel> ExportExcelActionItemMultipleTabAsync(ExportExcelActionItemMultipleTabCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelActionItemMultipleTabCommand, FileDownloadViewModel>(command);
        }

        public Task<UAUCByLevelExportExcelActionItemViewModel> ExportExcelActionItemAsync(ExportExcelActionItemCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelActionItemCommand, UAUCByLevelExportExcelActionItemViewModel>(command);
        }
    }
}
