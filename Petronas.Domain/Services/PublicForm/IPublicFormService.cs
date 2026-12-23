using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IPublicFormService
    {
        Task<string> SubmitPublicForm(UAUCReportPublicFormCommand command);

        Task<PaginatedResult<QrCodeViewModel>> GetAllQrCodes(GetAllQrCodesCommand command);

        Task<QrCodeViewModel> GetQrCodeById(GetQrCodeCommand command);

        Task<bool> CreateUpdateQrCode(CreateUpdateQrCodeCommand command);

        Task<QrCodeViewModel> GetQrCodeForPublicForm(GetQrCodeForPublicFormCommand cmd);

        Task<bool> CheckDuplicateQrCodeLocation(CheckDuplicateQrCodeLocationCommand cmd);

        Task<List<KeyValueViewModel>> GetQrActionBys(GetQrActionBysCommand cmd);
    }
}
