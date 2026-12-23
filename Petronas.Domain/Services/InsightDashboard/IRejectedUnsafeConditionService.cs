using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IRejectedUnsafeConditionService
    {
        Task<RejectedUnsafeConditionColumnChartViewModel> GetColumnChartAsync(GetRejectedUnsafeConditionColumnChartCommand request);
        Task<PaginatedResult<RejectedUnsafeConditionItemViewModel>> SearchAsync(SearchRejectedUnsafeConditionCommand request);
        Task<RejectedUnsafeConditionExportExcelViewModel> ExportExcelAsync(RejectedUnsafeConditionExportExcelCommand request);
    }
}
