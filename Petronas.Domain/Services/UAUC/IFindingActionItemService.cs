using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.ViewModel.FindingActionItem;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IFindingActionItemService
    {
        #region Finding
        Task<FindingViewModel> GetAsync(FindingSearchCommand command);

        Task<PaginatedResult<FindingViewModel>> SearchAsync(FindingSearchCommand request);

        Task<Guid> CreateAsync(FindingCreateCommand request);

        Task<Guid> UpdateAsync(FindingUpdateCommand request);

        Task<bool> DeleteAsync(FindingDeleteByIdCommand request);

        Task<FindingViewModel> GetFindingById(GetByIdCommand getByIdCommand);

        Task<bool> CheckHasFinding(CheckHasFindingCommand command);

        Task<bool> CheckHasActionItem(CheckHasActionItemCommand command);

        Task<bool> SubmitAllFinding(SubmitAllFindingCommand command);

        #endregion

        #region Action Item
        Task<PaginatedResult<ActionItemViewModel>> SearchActionItemFilter(ActionItemSearchCommand command);

        Task<int> CountActionItem(ActionItemCountCommand command);

        Task<ActionItemViewModel> GetActionItemById(GetByIdCommand body);

        Task<ActionItemViewModel> GetActionItemByFindingIdAsync(ActionItemSearchCommand command);

        Task<Guid> CreateActionItemAsync(CreateActionItemCommand command);

        Task<bool> UpdateActionItemAsync(ActionItemUpdateCommand command);

        Task<bool> RevisedDueDateAsync(RevisedDueDateCommand command);

        Task<bool> RevertRevisedDueDateAsync(RevertRevisedDueDateCommand command);

        Task<bool> ReassignActionPartyAsync(ReassignActionPartyCommand command);

        Task<bool> RevertReassignActionPartyAsync(RevertReassignActionPartyCommand command);

        Task<bool> ApproveReassignActionPartyAsync(ApproveReassignActionPartyCommand command);

        Task<bool> ApproveRevisedDueDateAsync(ApproveRevisedDueDateCommand command);

        Task<bool> RevertVerifyAsync(RevertVerifyCommand command);
        Task<bool> RevertActionItemCancellationAsync(RevertActionItemCancellationCommand command);

        Task<bool> DeleteActionItemById(DeleteByIdCommand command);

        Task<bool> CancelActionItemAsync(CancelActionItemCommand command);
        #endregion

    }
}
