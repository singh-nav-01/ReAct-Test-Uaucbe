using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface ITotalUaucService
    {
        Task<TotalUAUCLineChartViewModel> GetLineChartAsync(GetTotalUAUCLineChartCommand request);
        Task<PaginatedResult<TotalUAUCItemViewModel>> SearchAsync(SearchTotalUAUCCommand request);
        Task<TotalUAUCExportExcelViewModel> ExportExcelAsync(TotalUAUCExportExcelCommand request);
        Task<TotalManHoursLineChartViewModel> GetTotalManHoursLineChartAsync(GetTotalManHoursLineChartCommand request);
        Task<List<TotalManHoursTabViewModel>> GetTotalManHoursTabAsync(GetTotalManHoursTabCommand request);
    }
}
