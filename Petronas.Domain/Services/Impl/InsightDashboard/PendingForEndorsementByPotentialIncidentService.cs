using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class PendingForEndorsementByPotentialIncidentService : BaseService, IPendingForEndorsementByPotentialIncidentService
    {
        public PendingForEndorsementByPotentialIncidentService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<GetPendingForEndorsementByPIPieChartViewModel> GetTopActivitiesPieChartAsync(GetPendingForEndorsementByPIPieChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetPendingForEndorsementByPIPieChartCommand, GetPendingForEndorsementByPIPieChartViewModel>(request);
        }

        public Task<PendingForEndorsementByPILineChartViewModel> GetColumnLineChartAsync(GetPendingForEndorsementByPILineChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetPendingForEndorsementByPILineChartCommand, PendingForEndorsementByPILineChartViewModel>(request);
        }

        public Task<PaginatedResult<PendingForEndorsementByPIItemViewModel>> SearchAsync(SearchPendingForEndorsementByPICommand request)
        {
            return commandProcessor.ProcessAsync<SearchPendingForEndorsementByPICommand, PaginatedResult<PendingForEndorsementByPIItemViewModel>>(request);
        }

        public Task<PendingForEndorsementByPIExportExcelViewModel> ExportExcelAsync(PendingForEndorsementByPIExportExcelCommand request)
        {
            return commandProcessor.ProcessAsync<PendingForEndorsementByPIExportExcelCommand, PendingForEndorsementByPIExportExcelViewModel>(request);
        }
    }
}
