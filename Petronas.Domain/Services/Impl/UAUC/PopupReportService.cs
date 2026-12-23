using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class PopupReportService : BaseService, IPopupReportService
    {
        public PopupReportService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<PopupReportViewModel>> SearchPopupAsync(UAUCReportSearchPopupCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportSearchPopupCommand, PaginatedResult<PopupReportViewModel>>(request);
        }

        public Task<ExportUaucReportStreamViewModel> ExportPopupAsync(UAUCReportSearchPopupCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportSearchPopupCommand, ExportUaucReportStreamViewModel>(request);
        }
    }
}
