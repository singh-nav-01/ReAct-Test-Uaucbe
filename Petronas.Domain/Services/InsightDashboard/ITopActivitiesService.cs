using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface ITopActivitiesService
    {
        Task<TopActivitiesPieChartViewModel> GetTopActivitiesPieChartAsync(GetTopActivitiesPieChartCommand request);
        Task<TopActivitiesSubCategoryPieChartViewModel> GetTopActivitiesSubCategoryPieChartAsync(GetTopActivitiesSubCategoryPieChartCommand request);
        Task<TopActivitiesExportExcelViewModel> ExportExcelAsync(TopActivitiesExportExcelCommand request);
        Task<PaginatedResult<TopActivitiesItemViewModel>> SearchAsync(SearchTopActivitiesCommand request);
    }
}
