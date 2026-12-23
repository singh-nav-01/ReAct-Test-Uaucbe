using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class UaucOtherResumptionAuthorityReportService : BaseService, IUaucOtherResumptionAuthorityReportService
    {
        public UaucOtherResumptionAuthorityReportService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<UaucReportOtherResumptionAuthorityViewModel>> SearchAsync(SearchUAUCReportOtherResumptionAuthorityCommand request)
        {
            return commandProcessor.ProcessAsync<SearchUAUCReportOtherResumptionAuthorityCommand, PaginatedResult<UaucReportOtherResumptionAuthorityViewModel>>(request);
        }

        public Task<bool> CreateAsync(CreateUAUCReportOtherResumptionAuthorityCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUAUCReportOtherResumptionAuthorityCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(DeleteUAUCReportOtherResumptionAuthorityByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteUAUCReportOtherResumptionAuthorityByIdCommand, bool>(request);
        }

    }
}
