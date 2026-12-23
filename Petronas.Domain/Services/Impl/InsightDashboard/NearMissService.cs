using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class NearMissService : BaseService, INearMissService
    {
        public NearMissService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<NearMissExportExcelViewModel> ExportExcelAsync(NearMissExportExcelCommand request)
        {
            return commandProcessor.ProcessAsync<NearMissExportExcelCommand, NearMissExportExcelViewModel>(request);
        }

        public Task<NearMissLineChartViewModel> GetLineChartAsync(GetNearMissLineChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetNearMissLineChartCommand, NearMissLineChartViewModel>(request);
        }

        public Task<PaginatedResult<NearMissItemViewModel>> SearchAsync(SearchNearMissCommand request)
        {
            return commandProcessor.ProcessAsync<SearchNearMissCommand, PaginatedResult<NearMissItemViewModel>>(request);
        }
    }
}
