using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class PublicFormService : BaseService, IPublicFormService
    {
        public PublicFormService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<string> SubmitPublicForm(UAUCReportPublicFormCommand command)
        {
            return commandProcessor.ProcessAsync<UAUCReportPublicFormCommand, string>(command);
        }

        public Task<PaginatedResult<QrCodeViewModel>> GetAllQrCodes(GetAllQrCodesCommand command)
        {
            return commandProcessor.ProcessAsync<GetAllQrCodesCommand, PaginatedResult<QrCodeViewModel>>(command);
        }

        public Task<QrCodeViewModel> GetQrCodeById(GetQrCodeCommand command)
        {
            return commandProcessor.ProcessAsync<GetQrCodeCommand, QrCodeViewModel>(command);
        }

        public Task<bool> CreateUpdateQrCode(CreateUpdateQrCodeCommand command)
        {
            return commandProcessor.ProcessAsync<CreateUpdateQrCodeCommand, bool>(command);
        }

        public Task<QrCodeViewModel> GetQrCodeForPublicForm(GetQrCodeForPublicFormCommand command)
        {
            return commandProcessor.ProcessAsync<GetQrCodeForPublicFormCommand, QrCodeViewModel>(command);
        }

        public Task<bool> CheckDuplicateQrCodeLocation(CheckDuplicateQrCodeLocationCommand command)
        {
            return commandProcessor.ProcessAsync<CheckDuplicateQrCodeLocationCommand, bool>(command);
        }

        public Task<List<KeyValueViewModel>> GetQrActionBys(GetQrActionBysCommand command)
        {
            return commandProcessor.ProcessAsync<GetQrActionBysCommand, List<KeyValueViewModel>>(command);
        }
    }
}
