using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class ReportService : BaseService, IReportService
    {
        public ReportService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<ReportingByLocationViewModel>> SearchReportByLocationAsync(UAUCReportViewCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportViewCommand, PaginatedResult<ReportingByLocationViewModel>>(request);
        }

        public Task<PaginatedResult<ReportingByObserverNameViewModel>> SearchReportByObserverNameAsync(UAUCReportViewCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportViewCommand, PaginatedResult<ReportingByObserverNameViewModel>>(request);
        }

        public Task<PaginatedResult<ReportingByHazardClassificationViewModel>> SearchReportByHazardClassificationAsync(UAUCReportViewCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportViewCommand, PaginatedResult<ReportingByHazardClassificationViewModel>>(request);
        }

        public Task<ExportUaucReportViewModel> ExportToExcelAsync(ExportReportingCommand request)
        {
            return commandProcessor.ProcessAsync<ExportReportingCommand, ExportUaucReportViewModel>(request);
        }

        public Task<List<ReportingByHazardChartViewModel>> GetReportByHazardClassificationChartAsync(UAUCReportViewCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportViewCommand, List<ReportingByHazardChartViewModel>>(request);
        }
    }
}
