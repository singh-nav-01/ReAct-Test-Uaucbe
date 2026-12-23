using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.FindingActionItem;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class ActionItemActionVerifierService : BaseService, IActionItemActionVerifierService
    {
        public ActionItemActionVerifierService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<ActionItemActionVerifierViewModel>> SearchAsync(SearchActionItemActionVerifierCommand request)
        {
            return commandProcessor.ProcessAsync<SearchActionItemActionVerifierCommand, PaginatedResult<ActionItemActionVerifierViewModel>>(request);
        }

        public Task<bool> CreateAsync(CreateActionItemActionVerifierCommand request)
        {
            return commandProcessor.ProcessAsync<CreateActionItemActionVerifierCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(DeleteActionItemActionVerifierCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteActionItemActionVerifierCommand, bool>(request);
        }

    }
}
