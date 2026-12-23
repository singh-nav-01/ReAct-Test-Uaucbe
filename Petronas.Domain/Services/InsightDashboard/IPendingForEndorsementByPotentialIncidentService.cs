using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IPendingForEndorsementByPotentialIncidentService
    {
        Task<GetPendingForEndorsementByPIPieChartViewModel> GetTopActivitiesPieChartAsync(GetPendingForEndorsementByPIPieChartCommand request);
        Task<PendingForEndorsementByPILineChartViewModel> GetColumnLineChartAsync(GetPendingForEndorsementByPILineChartCommand request);
        Task<PaginatedResult<PendingForEndorsementByPIItemViewModel>> SearchAsync(SearchPendingForEndorsementByPICommand request);
        Task<PendingForEndorsementByPIExportExcelViewModel> ExportExcelAsync(PendingForEndorsementByPIExportExcelCommand command);
    }
}
