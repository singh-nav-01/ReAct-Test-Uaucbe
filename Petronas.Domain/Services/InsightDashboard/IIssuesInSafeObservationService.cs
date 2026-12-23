using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.InsightDashboard
{
    public interface IIssuesInSafeObservationService
    {
        Task<List<IssuesInSafeObservationTabViewModel>> GetTabAsync(GetIssuesInSafeObservationTabCommand command);
        Task<PaginatedResult<IssuesInSafeObservationItemViewModel>> SearchAsync(SearchIssuesInSafeObservationCommand command);
        Task<ExportExcelIssuesInSafeObservationViewModel> ExportExcelAsync(IssuesInSafeObservationExportExcelCommand command);
        Task<ExportExcelIssuesInSafeObservationMultipleTabViewModel> ExportExcelIssuesInSafeObservationMultipleTabAsync(ExportExcelIssuesInSafeObservationMultipleTabCommand command);

    }
}
