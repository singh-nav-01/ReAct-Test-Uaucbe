using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class RejectedUnsafeConditionService : BaseService, IRejectedUnsafeConditionService
    {
        public RejectedUnsafeConditionService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<RejectedUnsafeConditionColumnChartViewModel> GetColumnChartAsync(GetRejectedUnsafeConditionColumnChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetRejectedUnsafeConditionColumnChartCommand, RejectedUnsafeConditionColumnChartViewModel>(request);
        }

        public Task<PaginatedResult<RejectedUnsafeConditionItemViewModel>> SearchAsync(SearchRejectedUnsafeConditionCommand request)
        {
            return commandProcessor.ProcessAsync<SearchRejectedUnsafeConditionCommand, PaginatedResult<RejectedUnsafeConditionItemViewModel>>(request);
        }

        public Task<RejectedUnsafeConditionExportExcelViewModel> ExportExcelAsync(RejectedUnsafeConditionExportExcelCommand request)
        {
            return commandProcessor.ProcessAsync<RejectedUnsafeConditionExportExcelCommand, RejectedUnsafeConditionExportExcelViewModel>(request);
        }
    }
}
