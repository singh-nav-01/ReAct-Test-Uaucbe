using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.ViewModel.FindingActionItem;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IActionItemActionVerifierService
    {
        Task<PaginatedResult<ActionItemActionVerifierViewModel>> SearchAsync(SearchActionItemActionVerifierCommand request);
        Task<bool> CreateAsync(CreateActionItemActionVerifierCommand request);
        Task<bool> DeleteAsync(DeleteActionItemActionVerifierCommand request);
    }
}
