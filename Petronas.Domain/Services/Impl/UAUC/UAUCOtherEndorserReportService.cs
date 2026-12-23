using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class UaucOtherEndorserReportService : BaseService, IUaucOtherEndorserReportService
    {
        public UaucOtherEndorserReportService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<UaucOtherEndorserReportViewModel>> SearchAsync(SearchUAUCOtherEndorserReportCommand request)
        {
            return commandProcessor.ProcessAsync<SearchUAUCOtherEndorserReportCommand, PaginatedResult<UaucOtherEndorserReportViewModel>>(request);
        }

        public Task<bool> CreateAsync(CreateUAUCOtherEndorserReportCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUAUCOtherEndorserReportCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(DeleteUAUCOtherEndorserReportByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteUAUCOtherEndorserReportByIdCommand, bool>(request);
        }

    }
}
