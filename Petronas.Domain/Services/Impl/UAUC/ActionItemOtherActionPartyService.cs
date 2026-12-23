using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.FindingActionItem;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class ActionItemOtherActionPartyService : BaseService, IActionItemOtherActionPartyService
    {
        public ActionItemOtherActionPartyService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<ActionItemOtherActionPartyViewModel>> SearchAsync(SearchActionItemOtherActionPartyCommand request)
        {
            return commandProcessor.ProcessAsync<SearchActionItemOtherActionPartyCommand, PaginatedResult<ActionItemOtherActionPartyViewModel>>(request);
        }

        public Task<bool> CreateAsync(CreateActionItemOtherActionPartyCommand request)
        {
            return commandProcessor.ProcessAsync<CreateActionItemOtherActionPartyCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(DeleteActionItemOtherActionPartyCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteActionItemOtherActionPartyCommand, bool>(request);
        }

    }
}
