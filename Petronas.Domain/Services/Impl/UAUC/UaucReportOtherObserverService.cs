using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class UaucReportOtherObserverService : BaseService, IUaucOtherObserverReportService
    {
        public UaucReportOtherObserverService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<UaucOtherObserverViewModel>> SearchAsync(SearchOtherObserverCommand request)
        {
            return commandProcessor.ProcessAsync<SearchOtherObserverCommand, PaginatedResult<UaucOtherObserverViewModel>>(request);
        }

        public Task<bool> CreateAsync(CreateOtherObserverReportCommand request)
        {
            return commandProcessor.ProcessAsync<CreateOtherObserverReportCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(DeleteOtherObserverCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteOtherObserverCommand, bool>(request);
        }
    }
}
