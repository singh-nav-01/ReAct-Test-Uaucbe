using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IPopupReportService
    {
        Task<PaginatedResult<PopupReportViewModel>> SearchPopupAsync(UAUCReportSearchPopupCommand request);
        Task<ExportUaucReportStreamViewModel> ExportPopupAsync(UAUCReportSearchPopupCommand request);
    }
}
