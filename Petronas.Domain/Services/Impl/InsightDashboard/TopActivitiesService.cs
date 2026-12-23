using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class TopActivitiesService : BaseService, ITopActivitiesService
    {
        public TopActivitiesService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<TopActivitiesPieChartViewModel> GetTopActivitiesPieChartAsync(GetTopActivitiesPieChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetTopActivitiesPieChartCommand, TopActivitiesPieChartViewModel>(request);
        }

        public Task<TopActivitiesSubCategoryPieChartViewModel> GetTopActivitiesSubCategoryPieChartAsync(GetTopActivitiesSubCategoryPieChartCommand request)
        {
            return commandProcessor.ProcessAsync<GetTopActivitiesSubCategoryPieChartCommand, TopActivitiesSubCategoryPieChartViewModel>(request);
        }

        public Task<TopActivitiesExportExcelViewModel> ExportExcelAsync(TopActivitiesExportExcelCommand request)
        {
            return commandProcessor.ProcessAsync<TopActivitiesExportExcelCommand, TopActivitiesExportExcelViewModel>(request);
        }

        public Task<PaginatedResult<TopActivitiesItemViewModel>> SearchAsync(SearchTopActivitiesCommand request)
        {
            return commandProcessor.ProcessAsync<SearchTopActivitiesCommand, PaginatedResult<TopActivitiesItemViewModel>>(request);
        }
    }
}
