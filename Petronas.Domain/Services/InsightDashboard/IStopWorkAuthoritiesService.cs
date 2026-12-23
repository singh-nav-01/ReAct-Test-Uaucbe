using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IStopWorkAuthoritiesService
    {
        Task<StopWorkDonutChartByClassificationViewModel> GetDonutChartByClassificationAsync(GetStopWorkDonutChartByClassificationCommand request);
        Task<StopWorkDonutChartByLevelViewModel> GetDonutChartByLevelAsync(GetStopWorkDonutChartByLevelCommand request);
        Task<StopWorkDonutChartByCategoryViewModel> GetStopWorkDonutChartByCategoryAsync(GetStopWorkDonutChartByCategoryCommand request);
        Task<StopWorkDonutChartByPTWRelatedViewModel> GetStopWorkDonutChartByPTWRelatedAsync(GetStopWorkDonutChartByPTWRelatedCommand request);
        Task<StopWorkDonutChartViewModel> GetDonutChartAsync(GetStopWorkDonutChartCommand request);
        Task<StopWorkStackChartViewModel> GetStopWorkStopWorkStackChartAsync(GetStopWorkStopWorkStackChartCommand request);
        Task<PaginatedResult<StopWorkItemViewModel>> SearchAsync(SearchStopWorkCommand request);
        Task<StopWorkExportExcelViewModel> ExportExcelAsync(StopWorkExportExcelCommand request);
    }
}
