using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.HistoryTracking;
using Petronas.Domain.ViewModel.HistoryTracking;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class HistoryTrackingService : BaseService, IHistoryTrackingService
    {
        public HistoryTrackingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<HistoryTrackingViewModel>> GetAsync(GetMultipleHistoryTrackingsCommand request)
        {
            return commandProcessor.ProcessAsync<GetMultipleHistoryTrackingsCommand, PaginatedResult<HistoryTrackingViewModel>>(request);
        }
    }
}