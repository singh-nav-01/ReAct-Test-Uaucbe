using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public class StopWorkAuthoritiesService : BaseService, IStopWorkAuthoritiesService
    {
        public StopWorkAuthoritiesService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<StopWorkDonutChartByClassificationViewModel> GetDonutChartByClassificationAsync(GetStopWorkDonutChartByClassificationCommand request)
        {
            return commandProcessor.ProcessAsync<GetStopWorkDonutChartByClassificationCommand, StopWorkDonutChartByClassificationViewModel>(request);
        }

        public Task<StopWorkDonutChartByLevelViewModel> GetDonutChartByLevelAsync(GetStopWorkDonutChartByLevelCommand request)
        {
            return commandProcessor.ProcessAsync<GetStopWorkDonutChartByLevelCommand, StopWorkDonutChartByLevelViewModel>(request);
        }

        public Task<StopWorkDonutChartByCategoryViewModel> GetStopWorkDonutChartByCategoryAsync(GetStopWorkDonutChartByCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<GetStopWorkDonutChartByCategoryCommand, StopWorkDonutChartByCategoryViewModel>(request);
        }

        public Task<StopWorkDonutChartByPTWRelatedViewModel> GetStopWorkDonutChartByPTWRelatedAsync(GetStopWorkDonutChartByPTWRelatedCommand request)
        {
            return commandProcessor.ProcessAsync<GetStopWorkDonutChartByPTWRelatedCommand, StopWorkDonutChartByPTWRelatedViewModel>(request);
        }

        public Task<StopWorkDonutChartViewModel> GetDonutChartAsync(GetStopWorkDonutChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetStopWorkDonutChartCommand, StopWorkDonutChartViewModel>(request);
        }

        public Task<StopWorkStackChartViewModel> GetStopWorkStopWorkStackChartAsync(GetStopWorkStopWorkStackChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetStopWorkStopWorkStackChartCommand, StopWorkStackChartViewModel>(request);
        }

        public Task<PaginatedResult<StopWorkItemViewModel>> SearchAsync(SearchStopWorkCommand request)
        {
            return commandProcessor.ProcessAsync<SearchStopWorkCommand, PaginatedResult<StopWorkItemViewModel>>(request);
        }

        public Task<StopWorkExportExcelViewModel> ExportExcelAsync(StopWorkExportExcelCommand request)
        {
            return commandProcessor.ProcessAsync<StopWorkExportExcelCommand, StopWorkExportExcelViewModel>(request);
        }
    }
}
