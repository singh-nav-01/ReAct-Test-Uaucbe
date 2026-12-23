using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.InsightDashboard;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class QualityCheckingService : BaseService, IQualityCheckingService
    {
        public QualityCheckingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<List<QualityCheckingChartViewModel>> GetDonutChartAsync(GetQualityCheckingDonutChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetQualityCheckingDonutChartCommand, List<QualityCheckingChartViewModel>>(command);
        }

        public Task<PaginatedResult<QualityCheckingItemViewModel>> SearchAsync(SearchQualityCheckingCommand command)
        {
            return commandProcessor.ProcessAsync<SearchQualityCheckingCommand, PaginatedResult<QualityCheckingItemViewModel>>(command);
        }

        public Task<QualityCheckingExportExcelViewModel> ExportExcelAsync(QualityCheckingExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<QualityCheckingExportExcelCommand, QualityCheckingExportExcelViewModel>(command);
        }
    }
}
