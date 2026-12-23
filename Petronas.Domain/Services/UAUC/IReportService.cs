using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IReportService
    {

        Task<PaginatedResult<ReportingByLocationViewModel>> SearchReportByLocationAsync(UAUCReportViewCommand request);
        Task<PaginatedResult<ReportingByObserverNameViewModel>> SearchReportByObserverNameAsync(UAUCReportViewCommand request);
        Task<PaginatedResult<ReportingByHazardClassificationViewModel>> SearchReportByHazardClassificationAsync(UAUCReportViewCommand request);
        Task<ExportUaucReportViewModel> ExportToExcelAsync(ExportReportingCommand request);
        Task<List<ReportingByHazardChartViewModel>> GetReportByHazardClassificationChartAsync(UAUCReportViewCommand request);
    }
}
