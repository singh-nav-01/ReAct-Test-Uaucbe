using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class TotalUaucService : BaseService, ITotalUaucService
    {
        public TotalUaucService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<TotalUAUCLineChartViewModel> GetLineChartAsync(GetTotalUAUCLineChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetTotalUAUCLineChartCommand, TotalUAUCLineChartViewModel>(request);
        }

        public Task<PaginatedResult<TotalUAUCItemViewModel>> SearchAsync(SearchTotalUAUCCommand request)
        {
            return commandProcessor.ProcessAsync<SearchTotalUAUCCommand, PaginatedResult<TotalUAUCItemViewModel>>(request);
        }

        public Task<TotalUAUCExportExcelViewModel> ExportExcelAsync(TotalUAUCExportExcelCommand request)
        {
            return commandProcessor.ProcessAsync<TotalUAUCExportExcelCommand, TotalUAUCExportExcelViewModel>(request);
        }

        public Task<TotalManHoursLineChartViewModel> GetTotalManHoursLineChartAsync(GetTotalManHoursLineChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetTotalManHoursLineChartCommand, TotalManHoursLineChartViewModel>(request);
        }

        public Task<List<TotalManHoursTabViewModel>> GetTotalManHoursTabAsync(GetTotalManHoursTabCommand request)
        {
            return commandProcessor.ProcessAsync<GetTotalManHoursTabCommand, List<TotalManHoursTabViewModel>>(request);
        }
    }
}
