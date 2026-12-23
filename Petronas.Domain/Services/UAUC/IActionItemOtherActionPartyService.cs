using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.ViewModel.FindingActionItem;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IActionItemOtherActionPartyService
    {
        Task<PaginatedResult<ActionItemOtherActionPartyViewModel>> SearchAsync(SearchActionItemOtherActionPartyCommand request);
        Task<bool> CreateAsync(CreateActionItemOtherActionPartyCommand request);
        Task<bool> DeleteAsync(DeleteActionItemOtherActionPartyCommand request);
    }
}
