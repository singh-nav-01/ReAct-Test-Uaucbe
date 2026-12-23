using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.InsightDashboard;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public class IssuesInSafeObservationService : BaseService, IIssuesInSafeObservationService
    {
        public IssuesInSafeObservationService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<ExportExcelIssuesInSafeObservationViewModel> ExportExcelAsync(IssuesInSafeObservationExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<IssuesInSafeObservationExportExcelCommand, ExportExcelIssuesInSafeObservationViewModel>(command);
        }

        public Task<List<IssuesInSafeObservationTabViewModel>> GetTabAsync(GetIssuesInSafeObservationTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetIssuesInSafeObservationTabCommand, List<IssuesInSafeObservationTabViewModel>>(command);
        }

        public Task<PaginatedResult<IssuesInSafeObservationItemViewModel>> SearchAsync(SearchIssuesInSafeObservationCommand command)
        {
            return commandProcessor.ProcessAsync<SearchIssuesInSafeObservationCommand, PaginatedResult<IssuesInSafeObservationItemViewModel>>(command);
        }

        public Task<ExportExcelIssuesInSafeObservationMultipleTabViewModel> ExportExcelIssuesInSafeObservationMultipleTabAsync(ExportExcelIssuesInSafeObservationMultipleTabCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelIssuesInSafeObservationMultipleTabCommand, ExportExcelIssuesInSafeObservationMultipleTabViewModel>(command);
        }
    }
}
