using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface INearMissService
    {
        Task<NearMissLineChartViewModel> GetLineChartAsync(GetNearMissLineChartCommand request);
        Task<PaginatedResult<NearMissItemViewModel>> SearchAsync(SearchNearMissCommand request);
        Task<NearMissExportExcelViewModel> ExportExcelAsync(NearMissExportExcelCommand command);
    }
}
